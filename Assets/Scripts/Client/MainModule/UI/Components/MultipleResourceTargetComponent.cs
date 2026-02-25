using System;
using System.Collections.Generic;
using UApp.Client.CoreMechanic;
using UnityEngine;

namespace UApp.Client.UI.Components
{
    public class MultipleResourceTargetComponent : BaseResourceTargetComponent
    {
        /// <summary>
        /// Айдишники айтемов, которые может принимать этот таргет
        /// Если пусто то может принимать всех
        /// </summary>
        [Tooltip("Айдишники айтемов, которые может принимать этот таргет. Если пусто то может принимать всех")]
        [SerializeField] private List<string> _acceptedItemsIds;

        /// <summary>
        /// Подтипы айтемов, которые может принимать этот таргет
        /// Если пусто, то может принимать все типы айтемов.
        /// </summary>
        [Tooltip("Подтипы айтемов, которые может принимать этот таргет. Если пусто, то может принимать все типы айтемов.")]
        [SerializeField] private List<string> _acceptedItemsTypes;

        /// <summary>
        /// Айдишники айтемов, которые этот таргет не будет принимать.
        /// Если пусто то может принимать всех
        /// </summary>
        [Tooltip("Айдишники айтемов, которые не может принимать этот таргет")]
        [SerializeField] private List<string> _excludedItemsIds;

        /// <summary>
        /// Подтипы айтемов, которые этот таргет не будет принимать.
        /// Если пусто, то может принимать все типы айтемов.
        /// </summary>
        [Tooltip("Айдишники айтемов, которые не может принимать этот таргет")]
        [SerializeField] private List<string> _excludedItemsTypes;

        /// <summary>
        /// Кастомные префабы для уникальных сценариев. Если необходимо, чтобы какой-то айтем как-то уникально выпадал, 
        /// то делаем здесь ссылку на этот уникальный префаб.
        /// Из особенностей на этом уникальном префабе обязательно должен висеть <see cref="IRewardAgentComponent"/>
        /// </summary>
        [Tooltip("Кастомные префабы для уникальных сценариев. Если необходимо, чтобы какой-то айтем как-то уникально выпадал," +
            "то делаем здесь ссылку на этот уникальный префаб." +
            "Из особенностей на этом уникальном префабе обязательно должен висеть IRewardActionComponent")]
        [SerializeField] private List<ItemIdPrefab> _customActionPrefabs;

        public override bool IsUniversal => _acceptedItemsIds.Count + _excludedItemsIds.Count < 1;

        /// <summary>
        /// Чекает кастомные префабы.
        /// Если для этого таргета и этого айтема опредлен кастомный префаб, будет юзать его.
        /// Важно: На префабе обязан висеть <see cref="IRewardAgentComponent"/>
        /// </summary>
        /// <param name="itemId">Айдишник айтема, который выкидываем.</param>
        /// <returns>Префаб экшна, который полетит.</returns>
        public override GameObject GetPrefab(string itemId)
        {
            if (_customActionPrefabs.Count > 0)
            {
                for (int i = 0; i < _customActionPrefabs.Count; i++)
                {
                    if (_customActionPrefabs[i].itemId == itemId)
                    {
                        if (_customActionPrefabs[i].prefab == null)
                        {
                            throw new Exception($"Missed prefab link in _cutomPrefabs.");
                        }
                        if (_customActionPrefabs[i].prefab.GetComponent<IRewardAgentComponent>() != null)
                        {
                            return _customActionPrefabs[i].prefab;
                        }
                        else
                        {
                            throw new Exception($"Your prefab doesn't have an IRewardActionComponent implementation.");
                        }
                    }
                }
            }
            return base.GetPrefab(itemId);
        }

        /// <summary>
        /// Проверяет может ли таргет принять данный айтем?
        /// </summary>
        /// <param name="itemId">айдишник айтема, который выдается.</param>
        /// <returns>Может принять или нет.</returns>
        public override bool IsCanReceive(string itemId)
        {
            if (_acceptedItemsIds.Count > 0)
            {
                return _acceptedItemsIds.Contains(itemId);
            }

            if (_excludedItemsIds.Count > 0)
            {
                return !_excludedItemsIds.Contains(itemId);
            }

            return true;
        }
        public override bool IsCanReceive(string itemId, EntryType itemType)
        {
            if (!IsCanReceive(itemId))
                return false;

            if (_acceptedItemsTypes.Count > 0)
                return _acceptedItemsTypes.Contains(itemType.ToString());

            if (_excludedItemsTypes.Count > 0)
                return !_excludedItemsIds.Contains(itemType.ToString());

            return true;
        }

        public override void OnRewardArrive(UnifiedStockableItemView cortege)
        {
        }

        public override void OnRewardStartFly(UnifiedStockableItemView cortege)
        {
        }

        [Serializable]
        protected struct ItemIdPrefab
        {
            public string itemId;
            public GameObject prefab;
        }
    }
}
