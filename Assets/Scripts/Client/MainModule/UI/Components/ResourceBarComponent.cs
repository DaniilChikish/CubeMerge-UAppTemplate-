using UApp.Client.Services;
using UApp.Client.Signals;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Client.UI.Components
{
    public class ResourceBarComponent : ResourceCounterComponent
    {
        [SerializeField] private Image _barFill;

        [Inject] protected IStockCapacityService capacityService;
        private float _maxCount;

        protected override void OnStockChanged(StockChangedSignal signal)
        {
            base.OnStockChanged(signal);
            _maxCount = capacityService.GetStockMaterialCapacity(itemId);
        }
        protected override void SetCount(int value)
        {
            base.SetCount(value);
            _barFill.fillAmount = value / _maxCount;
        }
    }
}
