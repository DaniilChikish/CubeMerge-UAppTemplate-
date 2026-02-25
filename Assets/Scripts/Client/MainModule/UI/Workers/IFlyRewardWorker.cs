using System.Collections.Generic;
using UApp.Client.UI.Components;

namespace UApp.Client.UI.Workers
{
    /// <summary>
    /// Интерфейс обработчика для визуалазации получения награды в виде летящих предметов.
    /// Используется другими компонентами системы визуализации транзакций
    /// </summary>
    public interface IFlyRewardWorker : IRewardWorker
    {
        void RegisterTarget(IResourceTargetComponent resourceTargetComponent, bool isUniversal);
        void RemoveTarget(IResourceTargetComponent resourceTargetComponent);
        void CreateTask(UnifiedStockableItemView content, string mechanickTag, RewardViewParams viewParams);
        void CreateTask(IEnumerable<UnifiedStockableItemView> contents, string mechanickTag, RewardViewParams viewParams);
        IEnumerable<UnifiedStockableItemView> IdentifyEntity(IEnumerable<UnifiedStockableItemView> rewards);
    }
}
