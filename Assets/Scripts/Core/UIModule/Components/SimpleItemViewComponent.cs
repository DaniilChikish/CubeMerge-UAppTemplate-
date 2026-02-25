using UApp.Core.UI.Interfaces;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Данные для view которые будут отображаться
    /// </summary>
    [System.Serializable]
	public class ViewData : ICloneable
    {
		/// <summary>
		/// Основной спрайт для вью
		/// </summary>
		public Sprite Sprite;

		/// <summary>
		/// Массив текстов. В основном первым элементов хранится Title,
		/// вторым Description, и остальные опционально, например Count.
		/// Провайдит этот массив интерфейс IViewDataProviderable
		/// </summary>
		public string[] Texts;

		/// <summary>
		/// Ивент взаимодействия с элементом, например нажатие на кнопку
		/// </summary>
		public Action OnCommunicate;

		public ViewData(Sprite sprite, string[] texts, Action onCommunicate = default)
        {
			Sprite = sprite;
			Texts = texts;
			OnCommunicate = onCommunicate;
		}

        public object Clone()
        {
			return MemberwiseClone();
        }
    }

	/// <summary>
	/// Интерфейс для реализации провайда даты для view
	/// </summary>
	public interface IViewDataProviderable
    {
		public void SetViewData(ViewData viewData);

		public ViewData GetViewData();
	}

	/// <summary>
	/// Примитивный компонент для взаимодействия с визуалом материала. Нужен для красивого взаимодействия с примитивным 
	/// отображением материала в списке.
	/// </summary>
	public class SimpleItemViewComponent : MonoBehaviour, IViewDataProviderable, IUITutorialTarget
	{
		[SerializeField] private Image _itemIcon;
		[SerializeField] private BindLocale _titleText;
		[SerializeField] private BindLocale _descriptionText;
		[SerializeField] private TextMeshProUGUI _countText;

		[Space]
		[SerializeField] private Button _button;
		[SerializeField] private ViewData _viewData;

		[Header("SubSettings")]
		[SerializeField] private bool _isInteractableDependActionFill;

		string IUITutorialTarget.Key => _itemIcon.color == Color.white ? "FilledItem" : this.gameObject.name;

        RectTransform IUITutorialTarget.Rect => this.transform as RectTransform;

        Vector2 IUITutorialTarget.PositionOffset => Vector2.zero;

        Vector2 IUITutorialTarget.SizeOffset => Vector2.zero;

        bool IUITutorialTarget.IsSquare => true;

        bool IUITutorialTarget.UpdatePosition => false;

        Action IUITutorialTarget.OnClick => _button.onClick.Invoke;

        Action IUITutorialTarget.OnSelect => null;
        Action IUITutorialTarget.OnTouchDown => null;

        public void Setup(Sprite icon, string count, string titleKey, string descriptionKey) //adapter for old
		{
			var setViewData = new ViewData(icon, new string[] { titleKey, descriptionKey, count }, default);
			SetViewData(setViewData);
		}

		public void SetupAction(Action someAction)
        {
			if (_button == null)
				return;

			if(_isInteractableDependActionFill)
            {
				_button.interactable = someAction != null;
			}

			_button.onClick.RemoveAllListeners();
			_button.onClick.AddListener(() => someAction?.Invoke());
		}

		public void SetColor(Color color)
		{
			_itemIcon.color = color;
		}

        public void SetViewData(ViewData viewData)
        {
			_viewData = viewData;

			_itemIcon.sprite = viewData.Sprite;
			var texts = viewData.Texts;

			_titleText?.Localize(texts[0]);
			_descriptionText?.Localize(texts[1]);
			if(_countText)
				_countText.text = texts[2];

			SetupAction(viewData.OnCommunicate);
		}

        public ViewData GetViewData()
        {
			return _viewData;
		}

        void IUITutorialTarget.Highlight(bool enable)
        {
        }

        public void SetInteractable(bool enable)
        {
            _button.interactable = enable;
        }
    }
}