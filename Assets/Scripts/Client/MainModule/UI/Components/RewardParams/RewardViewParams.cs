using System;
using System.Collections.Generic;
using UApp.Client.CoreMechanic;
using UnityEngine;

namespace UApp.Client.UI.Components
{
    /// <summary>
    /// Універсальний контейнер для предметів
    /// </summary>
    public class UnifiedStockableItemView
    {
        public EntryType Type;
        public string Name;
        public string CustomName;
        public int Level;
        public int Instance;
        public int Count;

        public UnifiedStockableItemView()
        {

        }
        public static UnifiedStockableItemView CurrencyItemView(string item, int count)
        {
            return new UnifiedStockableItemView()
            {
                Name = item,
                Count = count,
                Type = EntryType.Currency,
            };
        }

        public static List<UnifiedStockableItemView> ConvertCurrency(IEnumerable<KeyValuePair<string, int>> currencyReward)
        {
            var output= new List<UnifiedStockableItemView>();
            foreach (var pair in currencyReward)
            {
                output.Add(UnifiedStockableItemView.CurrencyItemView(pair.Key, pair.Value));
            }
            return output;
        }
    }
    /// <summary>
    /// Содержит параметры отображения для обработчика(<see cref="IRewardWorker"/>)
    /// </summary>
    public class RewardViewParams
    {            
        /// <summary>
        /// Указать тип как именно игроку начислить награду, например:
        /// </summary>
        public string ViewType { get; private set; }
        /// <summary>
        /// Позиция старта в экранных координатах.
        /// </summary>
        public Vector3 Position { get; set; }

        /// <summary>
        /// Выдать награду по штучно!
        /// </summary>
        public bool ByPiece { set; get; }

        public string OverrideWindowName { get; set; }

        /// <summary>
        /// Колбек на завершение процесса визуального отображения
        /// </summary>
        public Action OnComplete { get; set; }
        public RewardViewParams(string type)
        {
            ViewType = type;
        }
        protected RewardViewParams(RewardViewParams clone, string type)
        {
            ViewType = type;
            Position = clone.Position;
            ByPiece = clone.ByPiece;
            OnComplete = clone.OnComplete;
        }
        public RewardViewParams SetPosition(Vector3 position)
        {
            Position = position;
            return this;
        }
        public RewardViewParams SetOnComplete(Action action)
        {
            OnComplete = action;
            return this;
        }
    }
}
