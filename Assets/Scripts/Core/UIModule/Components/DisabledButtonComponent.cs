using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
	/// <summary>
	/// Компонент для кнопки который делает ее некликабельной + визуально неактивной
	/// </summary>
	//[RequireComponent(typeof(Button))]
    public class DisabledButtonComponent : MonoBehaviour, IPointerClickHandler
    {
	    public Button Button { get; private set; }

	    /// <summary>
	    /// Клік по кнопці коли кнопка заблочена
	    /// </summary>
	    public Action<RectTransform> OnClickDisabled;

	    private List<Image> _images;
		
		private List<BindLocale> _textBindLocaleList;
		private List<TextMeshProUGUI> _textList;
		private readonly List<Material> _textBindLocaleMaterials = new List<Material>();
		private readonly List<Color> _textBindLocaleColors = new List<Color>();
		
		private readonly List<Material> _textMaterials = new List<Material>();
		private readonly List<Color> _textColors = new List<Color>();
		
		private Material _grayscaleMaterial;

		/// <summary>
		/// Викликається тільки коли кнопка заблочена
		/// </summary>
		/// <param name="eventData"></param>
		public void OnPointerClick(PointerEventData eventData)
		{
			OnClickDisabled?.Invoke(transform as RectTransform);
		}

		private void Awake()
		{
			_images = GetComponentsInChildren<Image>(true).ToList();
			_textBindLocaleList = GetComponentsInChildren<BindLocale>(true).ToList();

			_textList = new List<TextMeshProUGUI>();
			foreach (var text in GetComponentsInChildren<TextMeshProUGUI>(true))
			{
				//фильтруем текстовки которые не BindLocale
				if(_textBindLocaleList.Any(x => x.TextMesh == text))
					continue;
				_textList.Add(text);
			}
			
			Button = GetComponent<Button>();
			
			_textBindLocaleMaterials.Clear();
			_textBindLocaleColors.Clear();
			
			_textMaterials.Clear();
			_textColors.Clear();
			
			foreach (var textMeshPro in _textBindLocaleList)
			{
				_textBindLocaleMaterials.Add(textMeshPro.TextMesh.fontSharedMaterial);
				_textBindLocaleColors.Add(textMeshPro.TextMesh.color);
			}
			foreach (var textMeshPro in _textList)
			{
				_textMaterials.Add(textMeshPro.fontSharedMaterial);
				_textColors.Add(textMeshPro.color);
			}		
			_grayscaleMaterial = Resources.Load<Material>("Materials/GrayscaleMaterial");
		}

		private void OnEnable()
		{
			if (Button)
			{
				Button.interactable = false;
				var colors = Button.colors;
				colors.disabledColor = Color.white;
				Button.colors = colors;
			}

			foreach (var image in _images)
			{
				image.material = _grayscaleMaterial;
			}

			foreach (var textMeshPro in _textBindLocaleList)
			{
				textMeshPro.ChangeFontMaterial(textMeshPro.TextMesh.font.material);
				textMeshPro.TextMesh.color = Color.white;
			}
			
			foreach (var textMeshPro in _textList)
			{
				textMeshPro.fontMaterial = textMeshPro.font.material;
				textMeshPro.color = Color.white;
			}			
		}

		private void OnDisable()
		{
			foreach (var image in _images)
			{
				image.material = null;
			}

			if (Button)
			{
				Button.interactable = true;
			}

			for (var i = 0; i < _textBindLocaleList.Count; i++)
			{
				var textMeshPro = _textBindLocaleList[i];
				textMeshPro.ChangeFontMaterial(_textBindLocaleMaterials[i]);
				textMeshPro.TextMesh.color = _textBindLocaleColors[i];
			}
			
			for (var i = 0; i < _textList.Count; i++)
			{
				var textMeshPro = _textList[i];
				textMeshPro.fontMaterial = _textMaterials[i];
				textMeshPro.color = _textColors[i];
			}
		}
    }
}