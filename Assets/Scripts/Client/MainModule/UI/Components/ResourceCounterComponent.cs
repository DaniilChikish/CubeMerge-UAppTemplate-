using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using System;
using TMPro;
using UApp.Client.CoreMechanic;
using UApp.Client.DataModels.Private;
using UApp.Client.Managers;
using UApp.Client.Providers;
using UApp.Client.Signals;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Services.Assets;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utility.Extensions;
using Zenject;

namespace UApp.Client.UI.Components
{
    public class ResourceCounterComponent : BaseResourceTargetComponent
    {
        [Inject] private ISyncManager _syncManager;
        [Inject] private IRuntimeModelProvider _privateModelProvider;
        [Inject] private ISpriteAtlasProvider _atlasProvider;

        [ValidateInput(nameof(IsIdValid))]
        [SerializeField]
        protected string itemId;
        [SerializeField]
        protected Image icon;
        [SerializeField]
        protected bool staticOverrideIcon;

        [Required][SerializeField] private TextMeshProUGUI countText;
        [SerializeField] private bool showX;
        [SerializeField] private bool roundCashForm;

        [SerializeField] private float _minDurationAnim = 0.1f;
        [SerializeField] private float _maxDurationAnim = 0.45f;


        private IStockModel _stockModel;
        private int _currentCount;
        private Tweener _tweener;
        private IDisposable _subscription;
        private bool _lockAutoupdate;

        public override bool IsUniversal => false;

        private bool IsIdValid(string id)
        {
            return !string.IsNullOrWhiteSpace(id);
        }

        protected override async void OnEnable()
        {
            base.OnEnable();
            await UniTask.WaitUntil(() => _syncManager.IsInitialized());
            SetCount(0);
            if (this.gameObject.activeInHierarchy)
            {
                _stockModel = _privateModelProvider.Get<IStockModel>();

                if (_subscription == null)
                {
                    _subscription = MessageBroker.Default.Receive<StockChangedSignal>().Subscribe(OnStockChanged);
                }

                if (icon != null && !staticOverrideIcon)
                    icon.sprite = _atlasProvider.GetSprite(itemId, SpriteAtlasTag.items.ToString());
                UpdateCounter(false, null);
            }
        }

        private void OnDisable()
        {
            if (_subscription!=null)
            {
                _subscription.Dispose();
                _subscription = null;
            }
        }

        protected virtual void OnStockChanged(StockChangedSignal signal)
        {
            if (!_lockAutoupdate)
                UpdateCounter(true, null);
        }

        private void UpdateCounter(bool animate, int? count)
        {
            int dif;
            if (count.HasValue)
            {
                dif = count.Value;
            }
            else
            {
                dif = _stockModel.Count(itemId) - _currentCount;

            }
            if (dif == 0)
                return;

            if (!animate)
            {
                SetCount(_currentCount + dif);
            }
            else
            {
                if (_tweener != null)
                {
                    _tweener.Kill();
                    _tweener = null;
                }

                //длительность анимации счетчика
                var duration = 1f;
                //если счетчик должен сделать меньше чем 100 щелчков тогда уменьшаем длительность анимации
                if (dif <= 100)
                {
                    var t = Mathf.InverseLerp(1, 5, dif);
                    if (Mathf.Approximately(t, 0))
                    {
                        SetCount(_currentCount + dif);
                        return;
                    }
                    duration = Mathf.Lerp(0, duration, t);
                }

                duration = Mathf.Clamp(duration, _minDurationAnim, _maxDurationAnim);
                _tweener = DOVirtual.Float(_currentCount, _currentCount + dif, duration, value => SetCount((int)value))
                    .SetEase(Ease.OutCubic);
            }
        }

        protected virtual void SetCount(int c)
        {
            _currentCount = c;
            var s = roundCashForm ? _currentCount.ConvertToRoundCashForm() : _currentCount.ConvertToCashForm();
            countText.text = showX ? $"X{s}" : s;
        }

        public override bool IsCanReceive(string itemId)
        {
            return this.itemId == itemId;
        }

        public override bool IsCanReceive(string itemId, EntryType itemType)
        {
            return IsCanReceive(itemId);
        }

        public override void OnRewardStartFly(UnifiedStockableItemView cortege)
        {
            _lockAutoupdate = true;
        }

        public override void OnRewardArrive(UnifiedStockableItemView cortege)
        {
            _lockAutoupdate = false;
            UpdateCounter(true, cortege.Count);
        }
    }
}
