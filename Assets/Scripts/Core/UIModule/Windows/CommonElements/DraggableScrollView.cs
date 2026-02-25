using UApp.Core.UI.Windows.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using UApp.Core.UI.Windows.Controllers;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UnityEngine.UIElements;
using UApp.Core.UI.Windows.Components;

namespace UApp.Core.UI.Windows.CommonElements
{
    /// <summary>
    /// Скролл элементы которого можно тягать.
    /// В скролле должны быть <see cref="HoverComponent"/>
    /// Имеет кнопки стрелки для скролла
    /// </summary>
    [RequireComponent(typeof(HorizonScrollSnap))]
    public class DraggableScrollView : MonoBehaviour
    {
        /// <summary>
        /// Облачко которое будет всплывать при нажатии на элемент. Выд облачка нужно задать отдельно
        /// </summary>
        [SerializeField] private TipsComponent _tipsController;

        /// <summary>
        /// Вытащив обьект за пределы этого ректа начнется драг
        /// </summary>
        [SerializeField] private RectTransform _dragBorderRect;
        [SerializeField] private RectTransform _scrollBorderRect;
        [SerializeField] private ContentSizeFitter _contentSizeFitter;
        [SerializeField] private HorizontalLayoutGroup _layout;
        [SerializeField] private GameObject _itemPrefab;
        [SerializeField] private ScrollRect _scrollRect;

        [Header("Scroll turning depends from count elements")]
        [SerializeField] private bool _isTurningScrollFrom;
        [SerializeField] private int _minCountForScroll = 6;

        private HorizonScrollSnap _scrollSnap;
        
        [Inject] private DiContainer _diContainer;

        private readonly Dictionary<GameObject, HoverComponent> _items = new Dictionary<GameObject, HoverComponent>();

        private void Awake()
        {
            _scrollSnap = GetComponent<HorizonScrollSnap>();
        }

        protected void UpdateScrollStateFromCount()
        {
            if (!_isTurningScrollFrom)
                return;

            bool isTurnOn = _items.Count >= _minCountForScroll;
            _scrollRect.enabled = isTurnOn;
        }

        /// <summary>
        /// Создать элемент внутри скролла
        /// </summary>
        /// <param name="draggable">Элемент можно тягать</param>
        /// <param name="onTouchDown"></param>
        /// <param name="onTouchUp"></param>
        /// <param name="onDragStart"></param>
        /// <param name="onDrag"></param>
        /// <param name="onDragFinish"></param>
        /// <param name="onBackToPosition"></param>
        /// <returns>Элемент которому можно задать кастомный внешний вид</returns>
        public GameObject AddItemToScroll(bool draggable,
            Action onTouchDown = null,
            Action onTouchUp = null,
            Action<bool> onDragStart = null,
            Action<HoverComponent, Vector2> onDrag = null,
            Action<HoverComponent, bool> onDragFinish = null,
            Action<HoverComponent> onBackToPosition = null)
        {
            _layout.enabled = true;
            _contentSizeFitter.enabled = true;

            var item = _diContainer.InstantiatePrefab(_itemPrefab, _layout.transform);

            SetupItem(item.gameObject, draggable, onTouchDown, onTouchUp, onDragStart, onDrag, onDragFinish, onBackToPosition);
            return item;
        }

        /// <summary>
        /// Очистить скрол от элементов
        /// </summary>
        public void RemoveAllItems()
        {
            foreach (var item in _items)
            {
                Destroy(item.Key);
            }

            _items.Clear();
            UpdateScrollStateFromCount();
        }

        public void SetActive(bool active)
        {
            HideTips();
            foreach (var item in _items.Values)
            {
                item.SetActive(active);
            }
        }

        private void SetupItem(GameObject item,
            bool draggable,
            Action onTouchDown,
            Action onTouchUp,
            Action<bool> onDragStart,
            Action<HoverComponent, Vector2> onDrag,
            Action<HoverComponent, bool> onDragFinish,
            Action<HoverComponent> onBackToPosition)
        {
            var maskableGraphics = item.GetComponentsInChildren<MaskableGraphic>();
            var hoverComponent = item.GetComponentInChildren<HoverComponent>();
            hoverComponent.AttachScroll(_scrollSnap);

            _items.Add(item, hoverComponent);
            UpdateScrollStateFromCount();

            hoverComponent.DragDisabled = !draggable;
            hoverComponent.Init(_scrollBorderRect, _dragBorderRect);

            hoverComponent.OnTouchDownHandler = () =>
            {
                _contentSizeFitter.enabled = false;
                _layout.enabled = false;
                
                foreach (var maskableGraphic in maskableGraphics)
                    maskableGraphic.maskable = false;
                
                if (_tipsController != null)
                    _tipsController.ShowTip(hoverComponent.transform);
                onTouchDown?.Invoke();
            };

            hoverComponent.OnTouchUpHandler = () =>
            {
                HideTips();
                foreach (var maskableGraphic in maskableGraphics)
                {
                    if (maskableGraphic != null)
                        maskableGraphic.maskable = true;
                }
                onTouchUp?.Invoke();
            };

            hoverComponent.OnDragStartHandler = (isInDroptargetRect) =>
            {
                HideTips();
                onDragStart?.Invoke(isInDroptargetRect);
            };

            hoverComponent.OnDragHandler = (item, vector2) => { onDrag?.Invoke(item, vector2); };

            hoverComponent.OnDragFinishHandler = (item, inScroll) =>
            {
                HideTips();
                onDragFinish?.Invoke(item, inScroll);
            };

            hoverComponent.OnBackToPositionHandler = (item) =>
            {
                HideTips();
                foreach (var maskableGraphic in maskableGraphics)
                {
                    maskableGraphic.maskable = true;
                }
                onBackToPosition?.Invoke(item);
            };
        }

        public HoverComponent GetItemObject(string id)
        {
            foreach (var item in _items)
            {
                if (item.Key.name == id)
                    return item.Value;
            }
            return null;
        }
        
        /// <summary>
        /// Спрятать облачко с инфой об материальчике
        /// </summary>
        public void HideTips()
        {
            if (_tipsController != null)
                _tipsController.HideTip();
        }

        public void SetScrollValue(string itemName, GameObject requiredGO = null)
        {
            if(_items.Count <= 0) return;
            
            int targetIndex = 0;
            foreach (var pair in _items)
            {
                if (pair.Key.name == itemName)
                {
                    break;
                }
                targetIndex++;
            }

            _scrollSnap.SpecificScreenCommand(targetIndex);
        }
    }
}