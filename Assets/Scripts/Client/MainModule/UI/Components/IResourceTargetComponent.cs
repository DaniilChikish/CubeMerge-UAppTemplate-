using UApp.Client.CoreMechanic;
using UApp.Core.UI.HUD;
using UnityEngine;

namespace UApp.Client.UI.Components
{
    public interface IResourceTargetComponent
    {
        bool IsUniversal { get; }
        FadeHudGroup FadeHudGroup { get; }
        Transform TargetRect { get; }

        GameObject GetPrefab(string item1);
        bool IsCanReceive(string itemId);
        bool IsCanReceive(string itemId, EntryType itemType);
        void OnRewardStartFly(UnifiedStockableItemView cortege);
        void OnRewardArrive(UnifiedStockableItemView cortege);
    }
}
