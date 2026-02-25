using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UApp.Client.DataModels.Private;
using UApp.Client.Managers;
using UApp.Client.Providers;
using UApp.Client.Signals;
using UApp.Client.UI.Components;
using UniRx;
using UnityEngine;
using Random = UnityEngine.Random;

namespace UApp.Client.UI.Workers
{
    public class FlyRewardTask : IDisposable
    {
        private IStockModel _stockModel;
        private IItemProvider _itemProvider;

        private ItemsViewManagerConfig _config;

        private string _mechanickTag;
        /// <summary>
        /// Список наград: айди, количество, тип сущности
        /// </summary>
        private IEnumerable<UnifiedStockableItemView> _contents;
        public FlyRewardViewParams Params { get; private set; }

        /// <summary>
        /// Количество действий к выполнению
        /// </summary>
        private int _actionCount;

        // Нужен для получения парента для обьекта
        private ItemsViewTransactionManager _resourceManager;

        /// <summary>
        /// Callback об удалении текущего таска
        /// </summary>
        public delegate void DestroyTaskHandler(FlyRewardTask task);
        public event DestroyTaskHandler OnDestroyTask;

        private const int _taskRewardDelay = 250;
        private FlyRewardWorker _target;

        public FlyRewardTask( IStockModel stockModel,
                              IItemProvider itemProvider,
                              ItemsViewTransactionManager resourceManager)
        {
            _itemProvider = itemProvider;
            _stockModel = stockModel;
            _resourceManager = resourceManager;
        }

        public void Initialize(
            FlyRewardWorker target,
            ItemsViewManagerConfig config,
            string mechanickTag,
            IEnumerable<UnifiedStockableItemView> contents,
            RewardViewParams @params)
        {
            _target = target;
            _config = config;
            _mechanickTag = mechanickTag;
            _contents = contents;

            if (@params is FlyRewardViewParams flyParams)
                Params = flyParams;
            else
                Params = new FlyRewardViewParams(@params);

            StartProcess();
        }

        private async void StartProcess()
        {
            // 1. Подготавливаем данные, как именно будет выпадать награда,
            // с одной точки или с рандомных точек
            _actionCount = _contents.Count();
            bool isNeedToRandomPosition = _actionCount > 1; // если выпадающих материалов больше чем 1, то рандомим позицию
            if (Params.ByPiece)
            {
                isNeedToRandomPosition = true;    // Если параметр указан выдать игроку награду по штучке,
                                                  // то позицию выпадания награды нужно рандомизировать
            }

            //заводимо окрему змінну щоб рандом не накопичувався
            var spawnPosition = Params.Position;

            await UniTask.Delay(Params.DelayedStart);

            foreach (var cortege in _contents)
            {
                if (isNeedToRandomPosition)
                {
                    spawnPosition = RandomDisposition(Params.Position, cortege.Name);
                }

                DropReward(cortege, _mechanickTag, spawnPosition);

                await UniTask.Delay(_taskRewardDelay);        // время между появлением материальчиков    // 100
            }
        }

        /// <summary>
        /// Немного смещает позицию вылета материальчика
        /// </summary>
        private Vector3 RandomDisposition(Vector3 position, string materialID)
        {
            float offsetSpawnPosition = Screen.width / (_config == null ? 60 : _config.scatter);    // сила смещение позиции спавна материала

            // направление смещение по умолчанию
            Vector3 A = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0);

            // читаем конфиг ResourceManagerConfig, где для каждого материала указаны свои параметры спавна
            if (_config != null)
            {
                foreach (MaterialRewardConfig flyMaterialConfig in _config.rewardConfig)
                {
                    if (flyMaterialConfig.materialID == materialID)
                    {
                        A = new Vector3(Random.Range(flyMaterialConfig.minX, flyMaterialConfig.maxX),
                                         Random.Range(flyMaterialConfig.minY, flyMaterialConfig.maxY),
                                         0);
                        break;
                    }
                }
            }


            A.Normalize();
            A *= offsetSpawnPosition;

            position += A;

            position = new Vector3(position.x, position.y, 0f);

            return position;

        }

        /// <summary>
        /// Создать награду, которая полетит в каунтер игроку
        /// </summary>
        /// <param name="itemId">уникальный идентификатор награды, которую получит игрок</param>
        /// <param name="type">Item _type. items or units</param>
        /// <param name="count">количество награды</param>
        /// <param name="startPosition">позиция, с которой вылетит награда</param>
        private void DropReward(UnifiedStockableItemView cortege, string mechanickTag, Vector3 startPosition)
        {
            IResourceTargetComponent target;
            if (Params.CustomTarget != null)
                target = Params.CustomTarget;
            else
                target = _target.GetTarget(cortege.Name, cortege.Type);
            GameObject prefab = Params.CustomRewardAgent != null ? Params.CustomRewardAgent.gameObject : target.GetPrefab(cortege.Name);

            GameObject parentGO = _resourceManager.CreateParentToReward();  // создать GO родителя, для иконки с материалом
            parentGO.transform.position = target.TargetRect.position;        // позиционируем родителя в точке, куда материал должен полететь

            IRewardAgentComponent rewardAction = _target.InstantiateRewardAction(prefab, parentGO.transform);
            rewardAction.Init(cortege.Name, cortege.Type, cortege.Count, target);

            _resourceManager.flyrewardcount.Value++;

            target.OnRewardStartFly(cortege);
            if (target.FadeHudGroup)
            {               
                // Сообщить ResourceHudController контроллеру, что материал полетел в заданый таргет
                MessageBroker.Default.Publish(new StartOrFinishFlyResourceSignal
                (
                    StartOrFinishFlyResourceSignal.StateFly.Start,
                    target.FadeHudGroup.group,
                    target,
                    cortege.Name,
                    cortege.Count
                ));
            }

            rewardAction.Fly(
                startPosition,
                () => OnActionFinished(target, cortege, mechanickTag, parentGO)
            );
        }

        /// <summary>
        /// Колбэк по прилету каждого экшна в свой таргет.
        /// </summary>
        /// <param name="target">Monobehaviour, который контролирует поведение таргета при полете награды.</param>
        /// <param name="rewardItemId">ID айтема, который прилетел.</param>
        /// <param name="count">Количество штук айтемов, которые летели в этом экшне</param>
        /// <param name="parentGO">GameObject родителя, в котором была иконка материала, пока летела в конечную точку</param>
        private void OnActionFinished(IResourceTargetComponent target, UnifiedStockableItemView cortege, string mechanickTag, GameObject parentGO)
        {
            target.OnRewardArrive(cortege);

            // Удалить родителя иконки материала, пока иконка летела в конечную точку
            DestroyParentAsync(parentGO);

            _resourceManager.flyrewardcount.Value--;

            if (target.FadeHudGroup)
            {
                // Сообщить ResourceHudController контроллеру, что материал долетел в заданый таргет
                MessageBroker.Default.Publish(new StartOrFinishFlyResourceSignal
                (
                    StartOrFinishFlyResourceSignal.StateFly.Finish,
                    target.FadeHudGroup.group,
                    target,
                    cortege.Name,
                    cortege.Count
                ));
            }

            // Проверяем, если все задачи выполнены, то удалить текущею задачу
            _actionCount--;
            if (_actionCount <= 0)
            {
                OnDestroyTask?.Invoke(this);
            }
        }

        /// <summary>
        /// Удалить родителя иконки материала, пока иконка летела в конечную точку
        /// </summary>
        private async void DestroyParentAsync(GameObject parentGO)
        {
            await UniTask.Delay(500);

            GameObject.Destroy(parentGO);
            parentGO = null;
        }

        /// <summary>
        /// Освобождаем тут ресурсы, удаляем всё что нужно
        /// </summary>
        public void Dispose()
        {

        }
    }
}