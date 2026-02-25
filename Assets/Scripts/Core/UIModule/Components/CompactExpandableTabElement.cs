using Cysharp.Threading.Tasks;
using DG.Tweening;
using UApp.Core.UI.Windows.Components;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Контроллер вкладки в окне. Отвечает за смену картинок и твин разворачивания и сворачивания вкладки.
    /// </summary>
    [RequireComponent(typeof(IScalableButton))]
	public class CompactExpandableTabElement : BaseUiTabElement
	{
		[Space]
		[SerializeField] private Image _tabIcon;
		[SerializeField] private Sprite _activeIconSprite;
		[SerializeField] Sprite _unactiveIconSprite;

		[Space]
		[SerializeField] private Image _tabBackImage;
		[SerializeField] private Sprite _activeTabImage;
		[SerializeField] private Sprite _unactiveTabImage;

		[Space]
		[SerializeField] private RectTransform _titleTextTransform;

		[Space]
		[SerializeField] private float _maximizedTabExtraWidth = 20f;
		[SerializeField] private float _minimizedTabWidth = 88f;
		[SerializeField] private float tweenTime = 0.3f;
		[SerializeField] private ContentSizeFitter _titleSizeFitter;

		[Space]
		[SerializeField] private CounterDisplayComponent _counterComponent;

		private IScalableButton _button;
		private RectTransform _rectTransform;
		private List<Tween> _tweens = new List<Tween>();

		protected override void Awake()
		{
			base.Awake();
			_rectTransform = transform as RectTransform;
			_button = button as IScalableButton;
		}

		public override async void Activate()
		{
			foreach (var tween in _tweens)
			{
				if (tween.IsActive())
					tween.Kill();
			}
			_tweens.Clear();

			_titleSizeFitter.SetLayoutHorizontal();
			await UniTask.WaitForEndOfFrame();
			_button.KillScaleAndResetState();

			var newSize = _rectTransform.sizeDelta;
			newSize.x = _titleTextTransform.sizeDelta.x + _minimizedTabWidth + _maximizedTabExtraWidth;

			_tweens.Add(_rectTransform.DOSizeDelta(newSize, tweenTime));
			_tweens.Add(transform.DOScale(Vector3.one, tweenTime));
			//_tweens.Add(transform.DOScale(Vector3.one * 1.4f, tweenTime * 0.5f).SetLoops(2, LoopType.Yoyo));

			if (_tabIcon != null)
				_tabIcon.sprite = _activeIconSprite;
			if (_tabBackImage != null)
				_tabBackImage.sprite = _activeTabImage;
		}

		public override void Deactivate()
		{
			foreach (var tween in _tweens)
			{
				if (tween.IsActive())
					tween.Kill();
			}
			_tweens.Clear();

			var newSize = _rectTransform.sizeDelta;
			newSize.x = _minimizedTabWidth;

			_tweens.Add(_rectTransform.DOSizeDelta(newSize, tweenTime));
			_tweens.Add(transform.DOScale(_button.NormalStateScale, tweenTime));
			//_tweens.Add(transform.DOScale(Vector3.one * 0.9f, tweenTime * 0.5f).SetLoops(2, LoopType.Yoyo));

			if (_tabIcon != null)
				_tabIcon.sprite = _unactiveIconSprite;
			if (_tabBackImage != null)
				_tabBackImage.sprite = _unactiveTabImage;
		}

		public CounterDisplayComponent GetCounterComponent()
        {
			return _counterComponent;
        }
	}
}