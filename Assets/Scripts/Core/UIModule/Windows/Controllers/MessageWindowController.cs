using UApp.Core.UI.Components;
using UApp.Core.UI.Windows.Behaviors;
using System;
using UnityEngine;
using UnityEngine.UI;
using Utility.Extensions;

namespace UApp.Core.UI.Windows.Controllers
{
    /// <summary>
    /// Контроллер универсального окна сообщений.
    /// Умеет показывать заголовок, сообщение с параметрами, и кнопки: закрыть окно, зеленая и красная.
    /// Для зеленой и красной кнопок можно настроить текст.
    /// Для всех текстовк нужны ключи, локализация произойдет внутри.
    /// Красная и Зеленая кнопка показываются только если обработчик нажатия на соответствующую кнопку.
    /// Нажатие любой из трех кнопок приводит к закрытию окна.
    /// </summary>
    public class MessageWindowController : BaseWindowController<MessageWindowController.Params>
	{
		[SerializeField] private BindLocale _titleText;
		[SerializeField] private BindLocale _subtitleText;
		[SerializeField] private BindLocale _messageText;
		[SerializeField] private BindLocale _greenButtonText;
		[SerializeField] private BindLocale _neutralButtonText;
		[SerializeField] private BindLocale _redButtonText;
		[Space]
		[SerializeField] private Button _greenButton;
		[SerializeField] private Button _neutralButton;
		[SerializeField] private Button _redButton;
		[Space]
		[SerializeField] private GameObject _containerImageObj;
		[SerializeField] private Image _messageImage;
		[SerializeField] private Sprite _defaultImage;

		public const string PrefabName = "MessageWindow";

		private void ResetState()
		{
			if (_neutralButton)
			{
                _neutralButton.gameObject.SetActive(false);
                _neutralButton.onClick.RemoveAllListeners();
            }

			if (_greenButton)
			{
                _greenButton.gameObject.SetActive(false);
                _greenButton.onClick.RemoveAllListeners();
			}

			if (_redButton)
			{
                _redButton.gameObject.SetActive(false);
                _redButton.onClick.RemoveAllListeners();
			}
		}

		protected override void BeforeOpenHook()
		{
			base.BeforeOpenHook();

			ResetState();

			if (_greenButton)
			{
				if (CustomParams.OnGreenButtonClick != null)
				{
					if(_greenButtonText)
						_greenButtonText.Localize(CustomParams.GreenButtonTextKey);

					_greenButton.gameObject.SetActive(true);
					_greenButton.onClick.AddListener(FireClose);
					_greenButton.onClick.AddListener(() => CustomParams.OnGreenButtonClick());
				}
				else
				{
					_greenButton.gameObject.SetActive(false);
				}
			}

			if (_neutralButton)
			{
				if (CustomParams.OnNeutralButtonClick != null)
				{
					if(_neutralButtonText)
						_neutralButtonText.Localize(CustomParams.NeutralButtonTextKey);

					_neutralButton.gameObject.SetActive(true);
					_neutralButton.onClick.AddListener(FireClose);
					_neutralButton.onClick.AddListener(() => CustomParams.OnNeutralButtonClick());
				}
				else
				{
					_neutralButton.gameObject.SetActive(false);
				}
			}

			if (_redButton)
			{
				if (CustomParams.OnRedButtonClick != null)
				{
					if(_redButtonText)
						_redButtonText.Localize(CustomParams.RedButtonTextKey);

					_redButton.gameObject.SetActive(true);
					_redButton.onClick.AddListener(FireClose);
					_redButton.onClick.AddListener(() => CustomParams.OnRedButtonClick());
				}
				else
				{
					_redButton.gameObject.SetActive(false);
				}
			}

			SetImageLogic();

			if(_titleText)
				_titleText.Localize(CustomParams.TitleKey);

			if(_subtitleText)
				_subtitleText.Localize(CustomParams.SubtitleKey);

			if (_messageText)
			{
				if (string.IsNullOrEmpty(CustomParams.MessageText))
					_messageText.Localize(CustomParams.MessageKey);
				else
					_messageText.TextMesh.text = CustomParams.MessageText;

				if (!CustomParams.MessageParams.IsNullOrEmpty())
					_messageText.SetParams(CustomParams.MessageParams);
			}
		}

		private void SetImageLogic()
		{
			if (_messageImage)
			{
				if (CustomParams.SpriteSet != null)
				{
					_messageImage.sprite = CustomParams.SpriteSet;
				}
				else if (_defaultImage != null)
				{
					_messageImage.sprite = _defaultImage;
				}
			}
		}

		/// <summary>
		/// Параметры окна сообщений
		/// </summary>
		[Serializable]
		public class Params : BaseWindowParams
		{
			public string TitleKey;
			public string SubtitleKey;
			public string MessageKey;
			public string[] MessageParams;
			public string MessageText;
			public string GreenButtonTextKey;
			public string NeutralButtonTextKey;
			public string RedButtonTextKey;
			public Sprite SpriteSet;

			public Action OnGreenButtonClick;
			public Action OnNeutralButtonClick;
			public Action OnRedButtonClick;

			public Params()
			{
				WindowBehaviourType = typeof(PopUpWindowBehaviour);
			}
		}
	}
}
