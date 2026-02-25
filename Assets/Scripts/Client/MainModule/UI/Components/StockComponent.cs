using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using Zenject;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Компонент для отображения количества <see cref="itemId"/> на складе.
    /// Без учета временного склада
    /// С анимированым обновлением количества
    /// </summary>
    //public class StockComponent : MonoBehaviour
    //{
    //    [Inject] private SignalBus _signalBus;
    //    [Inject] private SyncManager _syncManager;
    //    [Inject] private BaseRuntimeModelProvider _privateModelProvider;

    //    [ValidateInput(nameof(IsIdValid))]
    //    [SerializeField]
    //    private string itemId;

    //    [Required] [SerializeField] private TextMeshProUGUI countText;
    //    [Label("Добавлять перед цифрами Х")]
    //    [SerializeField] private bool showX;

    //    [SerializeField] private float _minDurationAnim = 0.1f;
    //    [SerializeField] private float _maxDurationAnim = 0.45f;

    //    private IStockModel _stockManager;
    //    private int _currentCount;
    //    private Tweener _tweener;

    //    private bool _hasSubscribe = false;

    //    private bool IsIdValid(string ID)
    //    {
    //        return !string.IsNullOrWhiteSpace(ID);
    //    }

    //    private async void OnEnable()
    //    {
    //        await UniTask.WaitUntil(() => _syncManager.IsInitialized());
    //        _stockManager = _privateModelProvider.Get<IStockModel>();

    //        if (!_hasSubscribe)
    //        {
    //            _signalBus.Subscribe<StockChangedSignal>(OnStockChanged);
    //            _hasSubscribe = true;
    //        }

    //        UpdateCounter(false);
    //    }

    //    private void OnDisable()
    //    {
    //        if (_hasSubscribe)
    //        {
    //            _signalBus.Unsubscribe<StockChangedSignal>(OnStockChanged);
    //            _hasSubscribe = false;
    //        }
    //    }

    //    private void OnStockChanged()
    //    {
    //        UpdateCounter(true);
    //    }

    //    private void UpdateCounter(bool animate)
    //    {
    //        if (!animate)
    //        {
    //            ForceSetText(_stockManager.Value(itemId));
    //        }
    //        else
    //        {
    //            if (_tweener != null)
    //            {
    //                _tweener.Kill();
    //                _tweener = null;
    //            }

    //            var dif = _stockManager.Value(itemId) - _currentCount;
    //            if (dif == 0)
    //                return;

    //            //длительность анимации счетчика
    //            var duration = 1f;
    //            //если счетчик должен сделать меньше чем 100 щелчков тогда уменьшаем длительность анимации
    //            if (dif <= 100)
    //            {
    //                var t = Mathf.InverseLerp(1, 5, dif);
    //                if (Mathf.Approximately(t, 0))
    //                {
    //                    ForceSetText(_stockManager.Value(itemId));
    //                    return;
    //                }
    //                duration = Mathf.Lerp(0, duration, t);
    //            }

    //            duration = Mathf.Clamp(duration, _minDurationAnim, _maxDurationAnim);
    //            _tweener = DOVirtual.Float(_currentCount, _stockManager.Value(itemId), duration, value => ForceSetText((int)value))
    //                .SetEase(Ease.OutCubic);
    //        }
    //    }

    //    private void ForceSetText(int c)
    //    {
    //        _currentCount = c;
    //        countText.text = showX ? $"X{_currentCount.ConvertToCashForm()}" : _currentCount.ConvertToCashForm();
    //    }
    //}
}