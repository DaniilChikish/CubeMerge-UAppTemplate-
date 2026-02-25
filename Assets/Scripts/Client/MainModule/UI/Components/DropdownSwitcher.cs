using DG.Tweening;
using UApp.Core.UI.Components;
using NaughtyAttributes;
using TMPro;
using UnityEngine;

namespace UApp.Client.UI.Components
{
    [RequireComponent(typeof(TMP_Dropdown))]
    public class DropdownSwitcher : MonoBehaviour
    {
        [SerializeField] private HorizonBumpButton _nextButton;
        [SerializeField] private HorizonBumpButton _prevButton;
        [SerializeField, Range(0.0f, 1.0f)] private float _inactiveAlpha;
        private TMP_Dropdown _dropdown;


        private void Awake()
        {
            _nextButton.onClick.AddListener(Next);
            _prevButton.onClick.AddListener(Previous);
        }

        private TMP_Dropdown GetDropdown()
        {
            if(_dropdown == null )
            {
                _dropdown = GetComponent<TMP_Dropdown>();
            }

            return _dropdown;
        }

        private bool IsLowLimit()
        {
            return GetDropdown().value == 0;
        }

        private bool IsHighLimit()
        {
            return GetDropdown().value >= GetDropdown().options.Count - 1;
        }

        [Button("Next")]
        private void Next()
        {
            if (!IsHighLimit())
            {
                GetDropdown().value++;
            }

            RefreshInteractableStates();
        }

        [Button("Prev")]
        private void Previous()
        {
            if (!IsLowLimit())
            {
                GetDropdown().value--;
            }

            RefreshInteractableStates();
        }

        private void RefreshInteractableStates()
        {
            if (_nextButton)
            { 
                _nextButton.interactable = !IsHighLimit();
                _nextButton.image.SetAlpha(IsHighLimit() ? _inactiveAlpha : 1f);
            }

            if (_prevButton)
            {
                _prevButton.interactable = !IsLowLimit();
                _prevButton.image.SetAlpha(IsLowLimit() ? _inactiveAlpha : 1f);
            }
        }
    }
}
