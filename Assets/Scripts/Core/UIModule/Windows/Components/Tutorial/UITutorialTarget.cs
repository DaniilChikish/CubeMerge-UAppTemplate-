using UApp.Core.UI.Interfaces;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.Components
{
    public class UITutorialTarget : MonoBehaviour, IUITutorialTarget
    {
        [SerializeField] private RectTransform rect;
        [SerializeField] private Vector2 positionOffset;
        [SerializeField] private Vector2 sizeOffset;
        [SerializeField] private bool isSquare = true;
        [SerializeField] private bool updatePosition;
        [SerializeField] private Button button;
        public string Key => this.gameObject.name;

        public Vector2 PositionOffset => positionOffset;

        public Vector2 SizeOffset => sizeOffset;

        public bool IsSquare => isSquare;

        public bool UpdatePosition => updatePosition;

        public RectTransform Rect => rect ? rect : this.transform as RectTransform;

        public Action OnClick => button != null ? button.onClick.Invoke : (Action)null;
        public Action OnSelect => null;
        public Action OnTouchDown => null;
        public void Highlight(bool enable) { }

        public void SetInteractable(bool enable)
        {
            if (button != null)
                button.interactable = enable;
        }
    }
}
