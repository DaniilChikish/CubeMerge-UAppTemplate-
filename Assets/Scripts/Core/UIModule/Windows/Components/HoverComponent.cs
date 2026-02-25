using DG.Tweening;
using UApp.Core.UI.Windows.Behaviours;
using UApp.Core.UI.Windows.CommonElements;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Элемент который можно перетаскивать по экрану
    /// С его помощью можно сделать например посадку или сбор растений
    /// Можно поместить его в скролл
    /// </summary>
    public class HoverComponent : MonoBehaviour, 
		IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
	{
		private float _horizontalDistanceToLockDrag = 155;
		[SerializeField, Tooltip("Опциональное поле слегка меняющее поведение компонента")] 
		private HorizonScrollSnap _scrollRect;

		/// <summary>
		/// Нажали на элемент
		/// </summary>
		[NonSerialized] public Action OnTouchDownHandler;
		/// <summary>
		/// Отпустили элемент
		/// </summary>
		[NonSerialized] public Action OnTouchUpHandler;
		/// <summary>
		/// Элемент вытащили за границу
		/// </summary>
		[NonSerialized] public Action<bool> OnDragStartHandler;
		/// <summary>
		/// Событие начала перетаскивания элемента
		/// </summary>
		[NonSerialized] public Action OnDragBeginHandler;
		/// <summary>
		/// Таскаем элемент за пределами границ
		/// </summary>
		[NonSerialized] public Action<HoverComponent, Vector2> OnDragHandler;
		/// <summary>
		/// Законцили таскать элемен. bool - закончили таскать внутри границ
		/// </summary>
		[NonSerialized] public Action<HoverComponent, bool> OnDragFinishHandler;
		/// <summary>
		/// Элемент вернулся в свою начальную позицию
		/// </summary>
		[NonSerialized] public Action<HoverComponent> OnBackToPositionHandler;

		/// <summary>
		/// Граница за которой начинается драг
		/// </summary>
		private Vector3[] _dragRectCorners = new Vector3[4];
		private Vector3[] _scrollRectCorners = new Vector3[4];
		private RectTransform _dragBoundaryRect;
		private RectTransform _scrollBoundaryRect;

		private bool _touched;
		
		/// <summary>
		/// После клика элемент вытаскивали за границы
		/// </summary>
		private bool _dragged;

		private Transform _parent;
		private Transform _root;
		
		/// <summary>
		/// Драг отменили скролом вбок или он отключен
		/// </summary>
		private bool _cancelDrag;

		private IHighlightBehaviour _highlightBehaviour;

		/// <summary>
		/// Позиция в которой находился элемент до начала драга
		/// </summary>
		private Vector2 _startPosition;
		private float _canvasToScreenRatio = 1;
		private Vector2 _startDragPosition = Vector2.zero;

		private int _siblingIndex;
		private HorizonScrollSnap _scroll;

		private RectTransform _rectTransform;

		private bool _flyBackToPosition;

		/// <summary>
		/// Можно запретить драг элемента
		/// </summary>
		[NonSerialized] public bool DragDisabled;

		private bool _isInScrollRect;

		/// <summary>
		/// находится ли сейчас элемент внутры границ целевого прямоугольника
		/// </summary>
		public bool InDroptargetRect { get; private set; }

		public bool IsInOriginContainer => _isInScrollRect;

		private void Start()
		{
			_root = GetComponentInParent<Canvas>().transform;
			_rectTransform = (RectTransform) transform;
			
			//todo желательно оптимизировать этот GetComponentInParent
			var cs = GetComponentInParent<CanvasScaler>();
			_canvasToScreenRatio = 1 / GetScale(Screen.width, Screen.height, cs.referenceResolution, cs.matchWidthOrHeight);
			_highlightBehaviour = GetComponentInChildren<IHighlightBehaviour>();
		}

		/// <summary>
		/// Опциональная инициация
		/// </summary>
		/// <param name="scrollRect"></param>
		/// <param name="dropTargetRect"></param>
		public void Init(RectTransform scrollRect, RectTransform dropTargetRect = null)
		{
			_scrollBoundaryRect = scrollRect;
			CalculateScrollRectBorders();
			
			if(dropTargetRect == null)
				return;
			_dragBoundaryRect = dropTargetRect;
			CalculateDropTargetRectBorders();
		}

		public void SetActive(bool active)
		{
			if (active)
				enabled = true;
			else
			{
				if(_touched)
					return;
				enabled = false;
			}
		}

		private float GetScale(int width, int height, Vector2 scalerReferenceResolution, float scalerMatchWidthOrHeight)
		{
			return Mathf.Pow(width / scalerReferenceResolution.x, 1f - scalerMatchWidthOrHeight) *
			       Mathf.Pow(height / scalerReferenceResolution.y, scalerMatchWidthOrHeight);
		}

		public void AttachScroll(HorizonScrollSnap scroll)
		{
			_scrollRect = scroll;
		}

		/// <summary>
		/// Проверяем нужен нам скролл или нет
		/// Если в скролле контент меньше чем скролл тогда нам скролить не надо и мы не используем его
		/// </summary>
		private void SetScroll()
		{
			_scroll = _scrollRect != null && _scrollRect.NeedHorizontalScrollbar() ? _scrollRect : null;
		}

		/// <summary>
		/// Отменяем вытаскивание если проскролили больше <see cref="_horizontalDistanceToLockDrag"/>
		/// 	или вытащили елемент вправо или лево
		/// Если нет скролла тогда этот метод не вызывается
		/// </summary>
		/// <param name="dragDelta"></param>
		private void CheckNeedToCancelDrag(Vector2 dragDelta)
		{
			if (_dragged)
				return;

			var xPos = transform.position.x;
			if (xPos < _scrollRectCorners[0].x || xPos > _scrollRectCorners[2].x)
			{
				ReleaseItem();
				_cancelDrag = true;
				return;
			}

			if (Mathf.Abs(dragDelta.x) < _horizontalDistanceToLockDrag / _canvasToScreenRatio)
				return;

			if (_cancelDrag)
				return;
			ReleaseItem();
			_cancelDrag = true;
		}

		private void DragMove(Vector2 dragFrameDelta, Vector2 touchPositon)
		{
			if (_scroll != null && !_dragged)
				dragFrameDelta.x = 0;

			_rectTransform.anchoredPosition += dragFrameDelta * _canvasToScreenRatio;
			OnDragHandler?.Invoke(this, touchPositon);
		}

		private void ReleaseItem()
		{
			if (_dragged)
			{
				if (_parent != null)
					transform.SetParent(_parent);
				else
					Destroy(gameObject);
				_parent = null;
			}
			
			OnDragFinishHandler?.Invoke(this, false);
			InDroptargetRect = false;
			BackToStartPosition();
			_highlightBehaviour?.Highlight(false);
		}

		/// <summary>
		/// Установить границы области дропа
		/// </summary>
		private void CalculateDropTargetRectBorders()
		{
			if(_dragBoundaryRect == null)
				return;
			
			if (!_dragBoundaryRect.gameObject.activeInHierarchy)
				_dragRectCorners = new[] {Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero,};
			else
				_dragBoundaryRect.GetWorldCorners(_dragRectCorners);
		}
		
		/// <summary>
		/// Установить границы за которой начнется драг
		/// </summary>
		private void CalculateScrollRectBorders()
		{
			if (!_scrollBoundaryRect.gameObject.activeInHierarchy)
				_scrollRectCorners = new[] {Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero,};
			else
				_scrollBoundaryRect.GetWorldCorners(_scrollRectCorners);
		}

		private void BackToStartPosition()
		{
			_flyBackToPosition = true;
			_rectTransform.DOAnchorPos(_startPosition, 0.2f).OnComplete(OnItemBackToPosition);
		}

		private void OnItemBackToPosition()
		{
			transform.parent.SetSiblingIndex(_siblingIndex);
			OnBackToPositionHandler?.Invoke(this);
			_flyBackToPosition = false;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (_flyBackToPosition)
				return;

			CalculateDropTargetRectBorders();
			CalculateScrollRectBorders();
			
			SetScroll();

			_highlightBehaviour?.Highlight(true);

			OnTouchDownHandler?.Invoke();

			_startPosition = _rectTransform.anchoredPosition;
			_touched = true;
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			_highlightBehaviour?.Highlight(false);
			OnTouchUpHandler?.Invoke();
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			var parent = transform.parent;
			_siblingIndex = parent.GetSiblingIndex();
			parent.SetAsLastSibling();
			//Debug.Log($"GetSiblingIndex {transform.parent.GetSiblingIndex()}, parent {transform.parent}");
			
			_dragged = false;
			_cancelDrag = DragDisabled;
			if (_scroll != null)
				_scroll.OnBeginDrag(eventData);
			_startDragPosition = eventData.position;
			OnDragBeginHandler?.Invoke();
		}

		public void OnDrag(PointerEventData eventData)
		{
			CalculateDropTargetRectBorders();
			CalculateScrollRectBorders();
			
			if (!_dragged && _scroll != null)
				_scroll.OnDrag(eventData);

			if (_scroll != null)
				CheckNeedToCancelDrag(_startDragPosition - eventData.position);

			if (!_cancelDrag)
				DragMove(eventData.delta, eventData.position);

			var pos = transform.position;
			CheckLeaveScrollRect(pos);
			
			if(_dragRectCorners != null)
				CheckDropTargetRect(pos);
		}

		private void CheckDropTargetRect(Vector3 pos)
		{
			if (_cancelDrag)
				return;
			
			var isInBorder = pos.x > _dragRectCorners[0].x && pos.x < _dragRectCorners[2].x &&
			                 pos.y > _dragRectCorners[0].y && pos.y < _dragRectCorners[1].y;
			InDroptargetRect = isInBorder;
		}
		
		private void CheckLeaveScrollRect(Vector3 pos)
		{
			if (_cancelDrag)
				return;
			
			var isInScrollRect = pos.x > _scrollRectCorners[0].x && pos.x < _scrollRectCorners[2].x &&
			                     pos.y > _scrollRectCorners[0].y && pos.y < _scrollRectCorners[1].y;
			
			if (isInScrollRect == _isInScrollRect) 
				return;
			
			if (!isInScrollRect)
			{
				_dragged = true;
				OnDragStartHandler?.Invoke(isInScrollRect);
				
				if (_parent == null)
				{
					_parent = transform.parent;
					transform.SetParent(_root);
				}

				//делаем что бы элемент был ровно под пальцем
				_rectTransform.position = Input.mousePosition;
			}
			else
			{
				//OnDragFinishHandler?.Invoke(this, isInScrollRect); //fix craft
			}
				
			_isInScrollRect = isInScrollRect;
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (_scroll != null)
				_scroll.OnEndDrag(eventData);
			if (!_cancelDrag)
				ReleaseItem();
		}
	}
}
