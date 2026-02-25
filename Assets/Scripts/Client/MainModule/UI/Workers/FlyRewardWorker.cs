using System;
using System.Collections.Generic;
using UApp.Client.CoreMechanic;
using UApp.Client.DataModels.Private;
using UApp.Client.Managers;
using UApp.Client.Providers;
using UApp.Client.Signals;
using UApp.Client.UI.Components;
using UnityEngine;
using Zenject;

namespace UApp.Client.UI.Workers
{
    /// <summary>
    /// Класс который отвечает за отображение и работу с визуализацией награды которую получит пользователь
    /// в виде летящих предметов
    /// </summary>
    public class FlyRewardWorker : BaseRewardWorker, IFlyRewardWorker
    {
        /// <summary>
        /// Список таргетов, в которые может полететь метериальчик
        /// </summary>
        private List<IResourceTargetComponent> _targets = new List<IResourceTargetComponent>();
        
        /// <summary>
        /// Список задач. Каждой задаче нужно отправить в полет все материальчики, которые игрок получил 
        /// </summary>
        private List<FlyRewardTask> _taskList = new List<FlyRewardTask>();

        public override int Priority => 0;

        public FlyRewardWorker(
            DiContainer diContainer,
            ItemsViewTransactionManager resourceManager,
            ICurrencyProvider itemProvider,
            IStockModel stockModel)
            : base(diContainer, resourceManager, itemProvider, stockModel)
        {

        }

        public override bool CanExecute( RewardSignal signalData )
        {
            if ( signalData.Params.ViewType == default || signalData.Params.ViewType == RewardViewType.FlyMaterial.ToString()) {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Выкидывает указанную награду, в указанном количестве.
        /// Создает соответствующий gameObject <see cref="BaseRewardAgentComponent"/> в зависимости от того что выпадает.
        /// Так же награда будет фактически зачислена на склад.
        /// </summary>
        /// <param name="handleSignal"> Сигнал о том что нужно выкинуть награду. Содержит в себе все что нужно знать. <see cref="RewardSignal"/> </param>
        public override void Execute(RewardSignal signal)
        {
            var reward = signal.Reward;
            if (signal.Params.ByPiece)
            {
                reward = GetRewardsFilterByPiece(reward);
            }  
            var content = IdentifyEntity(reward);

            CreateTask(content, signal.MechanickTag, signal.Params);
        }
        public void CreateTask(UnifiedStockableItemView content, string mechanickTag, RewardViewParams viewParams)
        {
            // 2. Создать задачу. Каждой задаче нужно отправить в полет все материальчики, которые игрок получил 
            var rewardTask = diContainer.Instantiate<FlyRewardTask>();
            rewardTask.Initialize(
                this,
                config,
                mechanickTag,
                new List<UnifiedStockableItemView> { content },
                viewParams);

            rewardTask.OnDestroyTask += OnDestroyTask;

            _taskList.Add(rewardTask);
        }
        public void CreateTask(IEnumerable<UnifiedStockableItemView> contents, string mechanickTag, RewardViewParams viewParams)
        {
            // 2. Создать задачу. Каждой задаче нужно отправить в полет все материальчики, которые игрок получил 
            var rewardTask = diContainer.Instantiate<FlyRewardTask>();
            rewardTask.Initialize(
                this,
                config,
                mechanickTag,
                contents,
                viewParams);

            rewardTask.OnDestroyTask += OnDestroyTask;

            _taskList.Add(rewardTask);
        }
        /// <summary>
        /// Способ выдачи (фильтр) материлов поштучно + клэмп
        /// </summary>
        private IEnumerable<UnifiedStockableItemView> GetRewardsFilterByPiece(IEnumerable<UnifiedStockableItemView> rewards, int maxPiecePartCount = 5)
        {
            var output = new List<UnifiedStockableItemView>();
            foreach (var reward in rewards)
            {
                int countMaterial = reward.Count;
                int currentForEach = 0;
                for (int i = 0; i < countMaterial; i++)
                {
                    if (currentForEach >= maxPiecePartCount)
                    {
                        int last = countMaterial - maxPiecePartCount;
                        output.Add(UnifiedStockableItemView.CurrencyItemView(reward.Name, last));
                        break;
                    }
                    output.Add(UnifiedStockableItemView.CurrencyItemView(reward.Name, 1));
                    currentForEach++;
                }
            }

            return output;
        }

        /// <summary>
        /// Регистрируем таргет в Ревар Воркере
        /// Запоминает, что есть таргет, готовый принимать наградки.
        /// </summary>
        /// <param name="resourceTargetComponent"> Monobehaviour, который контролирует поведение таргета при полете награды.</param>
        /// <param name="isUniversal"> Определяет, если может принимать всех подряд, то самый низкий приоритет (в начало списка).</param>
        public void RegisterTarget(IResourceTargetComponent resourceTargetComponent, bool isUniversal)
        {
            if (!_targets.Contains(resourceTargetComponent))
            {
                if (isUniversal)
                {
                    // Недокостыль. Цель его - недопустить чтобы было 2 универсальные точки на канвасе.
                    // Универсальная точка на канвасе - это таргет, который имеет пустой массив _acceptedItemsIds
                    // И если _acceptedItemsIds пустой, значит он принимает в себя все все все материалы
                    // Формально, это иконка склада. 
                    // Иначе не сможем понимать куда будет лететь "сдача" от всех наград.
                    // В данном случаем в последний зарегистрированный универсальный таргет.
                    if (_targets.Count > 0 && _targets[0].IsUniversal)
                    {
                        _targets.RemoveAt(0);
                    }
                    _targets.Insert(0, resourceTargetComponent);
                }
                else
                {
                    _targets.Add(resourceTargetComponent);
                }
            }
        }
        
        /// <summary>
        /// Удаляем таргет в Ревар Воркере
        /// Удаляет из возможных целей, конкретный таргет.
        /// </summary>
        /// <param name="resourceTargetComponent"> таргет, который удаляется (выключается). </param>
        public void RemoveTarget(IResourceTargetComponent resourceTargetComponent)
        {
            _targets.Remove(resourceTargetComponent);
        }

        /// <summary>
        /// Выполнится callback, когда задача полностью отработает
        /// </summary>
        private void OnDestroyTask( FlyRewardTask task )
        {
            task.Params.OnComplete?.Invoke();
            if (!_taskList.Contains(task)) {
                return;
            }

            task.OnDestroyTask -= OnDestroyTask;
            task.Dispose();
            _taskList.Remove(task);
        }

        /// <summary>
        /// Создает гейм-обджект ребенком таргета, в который летит.
        /// таким образом сам полет проходит в нулевые локальные координаты.
        /// Выполнена реализация анимации таргета по прилету экшна <see cref="IResourceTargetComponent"/>
        /// </summary>
        /// <param name="prefabName">Имя префаба, который инстансим</param>
        /// <param name="target">родитель и он же цель куда лететь.</param>
        public IRewardAgentComponent InstantiateRewardAction(GameObject prefabName, Transform target)
        {
            var instance = diContainer.InstantiatePrefab(prefabName, target);
            instance.SetActive(false);
            return instance.GetComponent<IRewardAgentComponent>();
        }
       
        /// <summary>
        /// Перебираем с конца. Последние зарегистрированные таргеты и есть самые приоритетные.
        /// Очень важно следить за тем, чтобы ненужные таргеты удалялись, а нужные, соответственно, добавлялись вовремя.
        /// Будь то во время открытия окна или еще когда...
        /// </summary>
        /// <param name="itemId">Айтем, который выкидываем.</param>
        /// <param name="itemType">Под тип айтема, который выкидываем.</param>
        /// <returns><see cref="IResourceTargetComponent"/> Таргет, куда полетит наш айтем.</returns>
        public IResourceTargetComponent GetTarget(string itemId, EntryType itemType)
        {
            if (_targets.Count < 1) {
                throw new Exception($"No registered reward targets. No objects with RewardTargetComponent in Scene or RewardWorker didn't load.");
            }

            var result = _targets[0];
            for (var i = _targets.Count - 1; i > -1; i--)
            {
                if (_targets[i].IsCanReceive(itemId, itemType))
                {
                    result = _targets[i];
                    break;
                }
            }

            return result;
        }
        
    }
}