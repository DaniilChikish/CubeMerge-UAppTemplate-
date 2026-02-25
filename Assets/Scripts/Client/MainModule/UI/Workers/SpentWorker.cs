using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using UApp.Client.DataModels.Private;
using UApp.Client.Managers;
using UApp.Client.Signals;
using UApp.Client.UI.Components;
using UApp.Core.Main.Interfaces;
using UApp.Core.UI;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace UApp.Client.UI.Workers
{
    public class SpentWorker : ISpentWorker
    {
        private IStockModel _stockModel;
        private IUISoundAdapter _soundAdapter;
        private DiContainer _diContainer;
        private IAssetService _assetService;
        private ItemsViewTransactionManager _resourceManager;

        private Transform _spendRewardParent;

        public SpentWorker(DiContainer diContainer, IAssetService assetService, IStockModel stockModel, IUISoundAdapter soundAdapter)
        {
            _diContainer = diContainer;
            _assetService = assetService;
            _stockModel = stockModel;
            _soundAdapter = soundAdapter;
        }
        public async UniTask Initialize(ItemsViewTransactionManager resourceManager)
        {
            _resourceManager = resourceManager;
        }

        /// <summary>
        /// Выкидывает указанные материалы, которые игрок потратил, в указанном количестве.
        /// Создает соответствующий gameObject <see cref="DefaultSpentActionComponent"/> в зависимости от того что потратил игрок.
        /// Так же материал, который был потрачен, будет снят со склад.
        /// </summary>
        /// Сигнал о том, что нужно снять материал у игрока.
        /// Содержит в себе все что нужно знать. <see cref="SpentGiveOutSignal"/>
        /// </param>
        public void OnSpent(SpentSignal spentSignal)
        {
            if (_spendRewardParent == null)
                _spendRewardParent = _resourceManager.CreateParentToReward().transform;
            // Проверяем, если игрок тратит количество 0,
            // то показывать трачиваемый материал в количестве 0 не нужно
            foreach (KeyValuePair<string, int> material in spentSignal.Materials)
            {
                if (material.Value <= 0)
                {
                    return;
                }
            }

            if (spentSignal.ResourceTargetComponent != null)    // Сигнал имеет таргет?
            {
                IResourceTargetComponent resourceTarget = spentSignal.ResourceTargetComponent;

                // Вытащить с таргета префаб, который реализовывает полет материала
                GameObject spendActionToInstance = resourceTarget.GetPrefab(string.Empty);

                // Перебираем все материалы, и для каждого создать летающий материал
                foreach (var material in spentSignal.Materials)
                {
                    GameObject spendActionGO = _diContainer.InstantiatePrefab(spendActionToInstance, resourceTarget.TargetRect);
                    spendActionGO.transform.localPosition = Vector3.zero;

                    ISpentActionComponent spentAction = spendActionGO.GetComponent<ISpentActionComponent>();
                    spentAction.Init(material.Key, material.Value);

                    spentAction.Fly(
                        spentSignal.StartPosition, () => FinishFlySpentMaterial(material.Key, material.Value)
                    );
                }
            }
            else // в случае если сигнал не имеет таргета
            {
                float offsetSpawnPosition = 60f;    // смещение позиции спавна материала, если их количество больше чем 1

                // Если игрок одновременно потратил больше чем 1 материал, то нужно рандомизировать позицию
                bool isNeedRandomPosition = spentSignal.Materials.Count() >= 2 ? true : false;

                foreach (var pair in spentSignal.Materials)
                {
                    string itemId = pair.Key;
                    int count = pair.Value;

                    var startPos = spentSignal.StartPosition;
                    Vector3 spawnPosition = startPos;
                    if (isNeedRandomPosition)
                    {
                        Vector3 A = startPos;
                        Vector3 B = new Vector3(startPos.x + Random.Range(-1f, 1f), startPos.y + Random.Range(-1f, 1f), 0);

                        Vector3 C = B - A;
                        C.Normalize();
                        C *= offsetSpawnPosition;

                        spawnPosition += C;
                    }
                    DropSpentMaterial(itemId, count, spawnPosition);
                }
            }
        }

        /// <summary>
        /// Визуально отобразить потраченый материал игроком
        /// </summary>
        private async void DropSpentMaterial(string itemId, int count, Vector3 startPosition)
        {
            GameObject prefabToInstance = await _assetService.GetAssetAsync<GameObject>("FlyResources/Spent/DefaultSpentAction.prefab", GetType());
            GameObject spentGO = _diContainer.InstantiatePrefab(prefabToInstance, _spendRewardParent);
            spentGO.name = "spentFlyItem";

            ISpentActionComponent spentAction = spentGO.GetComponent<ISpentActionComponent>();
            spentAction.Init(itemId, count);

            spentAction.Fly(startPosition, () => FinishFlySpentMaterial(itemId, count));

           _soundAdapter.PlaySoundWindow(SoundTypeEvent.ButtonBuy.ToString());
        }

        /// <summary>
        /// Аннимация потраченого материала доигралась до конца
        /// </summary>
        private void FinishFlySpentMaterial(string itemId, int count) { }
    }
}