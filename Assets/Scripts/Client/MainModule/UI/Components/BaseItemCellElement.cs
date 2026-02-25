using System;
using TMPro;
using UApp.Core.UI.Components;
using UApp.Core.UI.Interfaces;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Client.UI.Windows.Elements
{
    /// <summary>
    /// Елемент иконочка, которая будет отображать материал в окне склада StockWindow
    /// Текущий селл можно использовать в слайдере LoopScrollRect
    /// </summary>
    public abstract class BaseItemCellElement : BaseLoopScrollItem, IUITutorialTarget
    {
        [SerializeField] protected BindLocale _titleTxt;
        [SerializeField] protected TextMeshProUGUI _countTxt;
        [SerializeField] protected Image _image;
        [SerializeField] private UAppLongPressButton _clickCollider;

        protected string materialID;
        public Image Image
        {
            get => _image;
            set => _image = value;
        }

        public string Key => materialID;

        public RectTransform Rect => this.transform as RectTransform;

        public virtual Vector2 PositionOffset => Vector2.zero;

        public virtual Vector2 SizeOffset => Vector2.zero;

        public virtual bool IsSquare => true;

        public virtual bool UpdatePosition => false;

        Action IUITutorialTarget.OnClick => _clickCollider.onClick.Invoke;

        public virtual Action OnSelect => null;

        public virtual Action OnTouchDown => _clickCollider.onTouchDown.Invoke;

        public void Awake()
        {
            _clickCollider?.onClick.RemoveAllListeners();
            _clickCollider?.onClick.AddListener(OnClick);
            _clickCollider?.onLongPress.RemoveAllListeners();
            _clickCollider?.onLongPress.AddListener(OnLongPress);
        }

        public string GetMaterialID() => materialID;

        protected abstract void OnClick();
        protected abstract void OnLongPress();

        public virtual void Highlight(bool enable)
        {
        }

        public virtual void SetInteractable(bool enable)
        {
            _clickCollider.interactable = enable;
        }
    }
}

