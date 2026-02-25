using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UApp.Client.CoreMechanic;
using UApp.Client.DataModels.Private;
using UApp.Client.Managers;
using UApp.Client.Providers;
using UApp.Client.Signals;
using UApp.Client.UI.Components;
using Zenject;

namespace UApp.Client.UI.Workers
{
    /// <summary>
    /// Базовый клас для общего функционала классов реализующих интерфейс IRewardWorker
    /// </summary>
    public abstract class BaseRewardWorker : IRewardWorker
    {
        protected DiContainer diContainer;
        protected ItemsViewTransactionManager resourceManager;
        protected ItemsViewManagerConfig config;
        private ICurrencyProvider _itemProvider;
        private IStockModel _stockModel;

        public abstract int Priority { get; }

        public BaseRewardWorker(
            DiContainer diContainer,
            ItemsViewTransactionManager resourceManager,
            ICurrencyProvider itemProvider,
            IStockModel stockModel)
        {   
            this.diContainer = diContainer;
            this.resourceManager = resourceManager;
            _itemProvider = itemProvider;
            _stockModel = stockModel;
        }
        public virtual async UniTask Initialize(ItemsViewManagerConfig config)
        {
            this.config = config;
        }
        public abstract bool CanExecute(RewardSignal signal);
        public abstract void Execute(RewardSignal signal);

        /// <summary>
        /// фильтрация списка наград, разделение айтемов и юнитов
        /// </summary>
        /// <param name="rewards"></param>
        /// <returns></returns>
        public IEnumerable<UnifiedStockableItemView> IdentifyEntity(IEnumerable<UnifiedStockableItemView> rewards)
        {
            EntryType type;
            foreach (var entity in rewards)
            {
                // если это не айтем, то, возможно юнит
                if (_itemProvider.IsCurrency(entity.Name))
                {
                    type = EntryType.Currency;
                }
                else
                {
                    type = EntryType.None;
                }
                entity.Type = type;
            }
            return rewards;
        }
    }
}
