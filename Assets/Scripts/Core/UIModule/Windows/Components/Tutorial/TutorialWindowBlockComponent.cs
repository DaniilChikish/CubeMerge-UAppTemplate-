using System;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Создает блокирующий объект и управляет им
    /// Используется в процессе туториальной презентации в окнах (демонстрационная  зацикленная анимация пальца с объектом)
    /// Блок располагается за панелью из которой нужно что-то вытащить и тем самым блокирует весь контент находящийся ниже
    /// </summary>
    public class TutorialWindowBlockComponent : MonoBehaviour
    {
        [Header("Optional override")]
        [SerializeField] private RectTransform _blocker;
        [SerializeField] private Image _overrideImage;

        private void Awake()
        {
            if(_blocker==null)
            {
                _blocker = new GameObject("Blocker").AddComponent<RectTransform>();

                _blocker.SetParent(transform);
                _blocker.SetAsFirstSibling();
                _blocker.anchorMin = Vector2.zero;
                _blocker.anchorMax = Vector2.one;
                _blocker.anchoredPosition = Vector3.zero;
                _blocker.sizeDelta = Vector2.zero;

                _overrideImage = _blocker.gameObject.AddComponent<Image>();
                _overrideImage.color = Color.clear;
            }

            Toggle(false);
        }

        public void Toggle(bool value) => _blocker.gameObject.SetActive(value);
    }
}