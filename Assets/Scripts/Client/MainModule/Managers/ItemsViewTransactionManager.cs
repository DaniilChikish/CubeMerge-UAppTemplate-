using Cysharp.Threading.Tasks;
using UApp.Client.Signals;
using UApp.Client.UI.Components;
using UApp.Client.UI.Workers;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UApp.Core.UI.HUD;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Client.Managers
{
    /// <summary>
    /// Менеджер системы визуального отображения транзакций с игровыми сущностями.Летающие материалы, сундуки все вот это...
    /// Управляет обработчиками для визуализации процессов.
    /// Подключение обработчиков к менеджеру осуществляется зенжектом по интерфейсам <see cref="IRewardWorker"/> (для обработчков транзакции начисления) и <see cref="ISpentWorker"/> (единый обработчик для транзакций списания)
    /// Принимает сигнал на отображение <see cref="SpentSignal"/>, <see cref="RewardSignal"/> и передает его тому обработчику который может его обработать.(обработчики сортируются по приоритету)
    /// </summary>
    public class ItemsViewTransactionManager : BaseAsyncBootable, IDisposable
    {
        private readonly DiContainer _diContainer;
        private readonly IAssetService _assetService;

        /// <summary>
        /// Класс помощник, который будет заниматся полетом материальчиков, которые игрок тратит
        /// </summary>
        public ISpentWorker SpentWorker { get; private set; }
        
        private ItemsViewManagerConfig _config = null;
        
        /// <summary>
        /// Список воркеров, которые выполнают логику начисление награды игроку
        /// </summary>
        private List<IRewardWorker> _rewardWorkers;

        /// <summary>
        /// Количество материалов, которые в данный момент летят c наградами
        /// Это все материалы, которые летят с наградами, не важно, в HUD или внутри окна
        /// </summary>
        public ReactiveProperty<int> flyrewardcount = new ReactiveProperty<int>();
        public IDisposable FlyRewardCountsSubscribe(Action<int> observer) => flyrewardcount.Subscribe(observer);
        
        public ItemsViewTransactionManager(DiContainer diContainer, IAssetService assetService) : base()
        {
            _diContainer = diContainer;
            _assetService = assetService;
        }

        /// <summary>
        /// Базовый метод. Подписываемся на выпадение всего что выпадает.
        /// </summary>
        public override async UniTask InitializeAsync()
        {
            await InitializeConfig();
            
            _rewardWorkers = _diContainer.ResolveAll<IRewardWorker>();
            _rewardWorkers.Sort((x, y) => -x.Priority.CompareTo(y.Priority));

            // Инициализируем воркеры, которые начисляют награду
            foreach (IRewardWorker rewardWorker in _rewardWorkers)
            {
                await rewardWorker.Initialize(_config);
            }
            SpentWorker = _diContainer.Resolve<ISpentWorker>();
            await SpentWorker.Initialize(this);

            // 3. Подписываемся на сигналы о получении награды или когда игрок что то тратит
            MessageBroker.Default.Receive<RewardSignal>().Subscribe(OnGiveOut).AddTo(disposables);           
            MessageBroker.Default.Receive<SpentSignal>().Subscribe(OnSpent).AddTo(disposables);             
        }
        
        /// <summary>
        /// Инициализировать конфиг 
        /// </summary>
        private async Task InitializeConfig()
        {
            // 1. Вытащить с админки путь к префабу с параметрами для настройки материальчиков, которые будут лететь
            string prefabConfigPath = "FlyResources/ResourceManagerConfig.prefab";    
               
            // 2. Вытащить с проекта инстанс GameObject-а 
            GameObject contentPrefabToInstance = await _assetService.GetAssetAsync<GameObject>(prefabConfigPath, GetType());

            if (contentPrefabToInstance == null) {
                return;
            }

            GameObject configGO = GameObject.Instantiate(contentPrefabToInstance, null);
            _config = configGO.GetComponent<ItemsViewManagerConfig>();
        }

        /// <summary>
        /// Игрок получил какую то награду
        /// </summary>
        private void OnGiveOut( RewardSignal signalData )
        {
            // Перебираем все воркеры, находим нужный,
            // и пытаемся подходящим воркером начислить игроку награду
            foreach ( IRewardWorker rewardWorker in _rewardWorkers)
            {
                if (rewardWorker.CanExecute(signalData))
                {
                    rewardWorker.Execute(signalData);
                    return;
                }
            }
        }

        /// <summary>
        /// Игрок что то потратил
        /// </summary>
        private void OnSpent(SpentSignal signal)
        {
            SpentWorker.OnSpent(signal);
        }

        /// <summary>
        /// Создать родителя для материальчика, который получил игрок
        /// </summary>
        public GameObject CreateParentToReward()
        {
            // TODO в будущем, возможно нужно не создавать каждый раз новый GO, а брать его с пулла обьектов

            // Создать GO, который будет родителем для всех партиклов, которые будут появлятся,
            // когда игрок что то тратит или получает
            GameObject go = new GameObject("ParentToReward");
            go.transform.SetParent(HudController.Instance.transform);
            go.transform.localScale = Vector3.one;

            Canvas rewardParentCanvas = go.AddComponent<Canvas>();
            rewardParentCanvas.overrideSorting = true;
            rewardParentCanvas.sortingOrder = 20;

            return go;
        }
    }
}