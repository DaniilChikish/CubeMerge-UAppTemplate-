using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utility;
using Utility.Extensions;

namespace UApp.Core.UI.Windows.CommonElements
{
    /// <summary>
    /// Скопировал и немного переделал <see cref="UnityEngine.UI.Extensions.ScrollSnap"/>
    /// </summary>
    [ExecuteInEditMode]
    [RequireComponent(typeof(ScrollRect))]
    [AddComponentMenu("UI/Extensions/Enixan Scroll Snap")]
    public class HorizonScrollSnap : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        // needed because of reversed behaviour of axis Y compared to X
        // (positions of children lower in children list in horizontal directions grows when in vertical it gets smaller)
        public enum ScrollDirection
        {
            Horizontal,
            Vertical
        }

        private Tweener _moveTweener;

        private Sequence _moveSequence;

        private ScrollRect _scroll_rect;

        private RectTransform _scrollRectTransform;

        private Transform _listContainerTransform;

        //private RectTransform _rectTransform;

        private int _pages;

        private int _startingPage = 0;

        // anchor points to lerp to see child on certain indexes
        private Vector3[] _pageAnchorPositions;

        private Vector3 _lerpTarget;

        private bool _lerp;

        // item list related
        private float _listContainerMinPosition;

        private float _listContainerMaxPosition;

        private float _listContainerSize;

        private RectTransform _listContainerRectTransform;

        private Vector2 _listContainerCachedSize;

        private int _itemsCount;

        // drag related
        private bool _startDrag = true;

        private Vector3 _positionOnDragStart = new Vector3();

        private int _pageOnDragStart;

        private bool _fastSwipeTimer = false;

        private int _fastSwipeCounter = 0;

        private int _fastSwipeTarget = 10;

        [Tooltip("Button to go to the next page. (optional)")]
        public Button NextButton;

        [Tooltip("Button to go to the previous page. (optional)")]
        public Button PrevButton;

        [Tooltip("Number of items visible in one page of scroll frame.")]
        [RangeAttribute(1, 100)]
        public int ItemsVisibleAtOnce = 1;
        
        [Tooltip("Размер одного элемента в скролле. Изходя из этого размера и сколько их видно за раз задаем размер скролла")]
        public int ItemSize = 100;
        
        [Tooltip("Влияет ли размер итема и их количество в скролле на размер скролла")]
        public bool FixedScrollSize;

        [Tooltip("If you wish to update scrollbar numberOfSteps to number of active children on list.")]
        public bool LinkScrolbarSteps = false;

        public Boolean UseFastSwipe = true;

        public int FastSwipeThreshold = 100;

        public delegate void PageSnapChange(int page);

        public event PageSnapChange onPageChange;

        public ScrollDirection direction = ScrollDirection.Horizontal;

        // Use this for initialization
        void Start()
        {
            _lerp = false;

            _scroll_rect = gameObject.GetComponent<ScrollRect>();
            _scrollRectTransform = gameObject.GetComponent<RectTransform>();
            _listContainerTransform = _scroll_rect.content;
            _listContainerRectTransform = _listContainerTransform.GetComponent<RectTransform>();

            //_rectTransform = _listContainerTransform.gameObject.GetComponent<RectTransform>();
            UpdateScrollSize();
            UpdateListItemPositions();

            PageChanged(CurrentPage());

            if (NextButton)
            {
                NextButton.GetComponent<Button>().onClick.AddListener(() =>
                {
                    NextScreen();
                });
            }

            if (PrevButton)
            {
                PrevButton.GetComponent<Button>().onClick.AddListener(() =>
                {
                    PreviousScreen();
                });
            }
            if (_scroll_rect.horizontalScrollbar != null && _scroll_rect.horizontal)
            {
                
                   var hscroll = _scroll_rect.horizontalScrollbar.gameObject.GetOrAddComponent<EnixanScrollSnapScrollbarHelper>();
                hscroll.ss = this;
            }
            if (_scroll_rect.verticalScrollbar != null && _scroll_rect.vertical)
            {
                var vscroll = _scroll_rect.verticalScrollbar.gameObject.GetOrAddComponent<EnixanScrollSnapScrollbarHelper>();
                vscroll.ss = this;
            }
        }

        public bool NeedHorizontalScrollbar()
        {
            return _scroll_rect.NeedHorizontalScrollbar();
        }

        public void UpdateScrollSize()
        {
            if (FixedScrollSize)
                return;

            var prevSizeDelta = _scrollRectTransform.sizeDelta;
            
            if (direction == ScrollDirection.Horizontal)
            {
                _scrollRectTransform.sizeDelta =
                    new Vector2((_itemsCount > ItemsVisibleAtOnce ? ItemsVisibleAtOnce : _itemsCount) * ItemSize,
                        _scrollRectTransform.sizeDelta.y);
            }
            else
            {
                _scrollRectTransform.sizeDelta = new Vector2(_scrollRectTransform.sizeDelta.x,
                    (_itemsCount > ItemsVisibleAtOnce ? ItemsVisibleAtOnce : _itemsCount) * ItemSize);
            }
            
            if(prevSizeDelta != _scrollRectTransform.sizeDelta)
                LayoutRebuilder.MarkLayoutForRebuild(transform.parent as RectTransform);
        }

        public void UpdateListItemPositions()
        {
            if (!_listContainerRectTransform.rect.size.Equals(_listContainerCachedSize))
            {
                // checking how many children of list are active
                int activeCount = 0;

                foreach (var tr in _listContainerTransform)
                {
                    if (((Transform)tr).gameObject.activeInHierarchy)
                    {
                        activeCount++;
                    }
                }

                // if anything changed since last check reinitialize anchors list
                _itemsCount = 0;
                Array.Resize(ref _pageAnchorPositions, activeCount);

                if (activeCount > 0)
                {
                    _pages = Mathf.Max(activeCount - ItemsVisibleAtOnce + 1, 1);

                    if (direction == ScrollDirection.Horizontal)
                    {
                        // looking for list spanning range min/max
                        _scroll_rect.horizontalNormalizedPosition = 0;
                        _listContainerMaxPosition = _listContainerTransform.localPosition.x;
                        _scroll_rect.horizontalNormalizedPosition = 1;
                        _listContainerMinPosition = _listContainerTransform.localPosition.x;

                        _listContainerSize = _listContainerMaxPosition - _listContainerMinPosition;

                        for (var i = 0; i < _pages; i++)
                        {
                            _pageAnchorPositions[i] = new Vector3(
                                _listContainerMaxPosition - ItemSize * i,
                                _listContainerTransform.localPosition.y,
                                _listContainerTransform.localPosition.z
                            );
                        }
                    }
                    else
                    {
                        //Debug.Log ("-------------looking for list spanning range----------------");
                        // looking for list spanning range
                        _scroll_rect.verticalNormalizedPosition = 1;
                        _listContainerMinPosition = _listContainerTransform.localPosition.y;
                        _scroll_rect.verticalNormalizedPosition = 0;
                        _listContainerMaxPosition = _listContainerTransform.localPosition.y;

                        _listContainerSize = _listContainerMaxPosition - _listContainerMinPosition;

                        for (var i = 0; i < _pages; i++)
                        {
                            _pageAnchorPositions[i] = new Vector3(
                                _listContainerTransform.localPosition.x,
                                _listContainerMinPosition + ItemSize * i,
                                _listContainerTransform.localPosition.z
                            );
                        }
                    }

                    UpdateScrollbar(LinkScrolbarSteps);
                    _startingPage = Mathf.Min(_startingPage, _pages);
                    ResetPage();
                }

                var prevItemsCount = _itemsCount;
                _itemsCount = activeCount;
                _listContainerCachedSize.Set(_listContainerRectTransform.rect.size.x, _listContainerRectTransform.rect.size.y);
                
                if (prevItemsCount != activeCount)
                {
                    PageChanged(CurrentPage());
                }
            }
        }

        public void ResetPage()
        {
            if (direction == ScrollDirection.Horizontal)
            {
                _scroll_rect.horizontalNormalizedPosition = _pages > 1 ? (float)_startingPage / (float)(_pages - 1) : 0;
            }
            else
            {
                _scroll_rect.verticalNormalizedPosition = _pages > 1 ? (float)(_pages - _startingPage - 1) / (float)(_pages - 1) : 0;
            }
        }

        private void UpdateScrollbar(bool linkSteps)
        {
            if (linkSteps)
            {
                if (direction == ScrollDirection.Horizontal)
                {
                    if (_scroll_rect.horizontalScrollbar != null)
                    {
                        _scroll_rect.horizontalScrollbar.numberOfSteps = _pages;
                    }
                }
                else
                {
                    if (_scroll_rect.verticalScrollbar != null)
                    {
                        _scroll_rect.verticalScrollbar.numberOfSteps = _pages;
                    }
                }
            }
            else
            {
                if (direction == ScrollDirection.Horizontal)
                {
                    if (_scroll_rect.horizontalScrollbar != null)
                    {
                        _scroll_rect.horizontalScrollbar.numberOfSteps = 0;
                    }
                }
                else
                {
                    if (_scroll_rect.verticalScrollbar != null)
                    {
                        _scroll_rect.verticalScrollbar.numberOfSteps = 0;
                    }
                }
            }
        }

        public float speed = 7.5f;
        
        void LateUpdate()
        {
            UpdateScrollSize();
            UpdateListItemPositions();

            if (_lerp)
            {
                UpdateScrollbar(false);
                var t = Vector3.Distance(_listContainerTransform.localPosition, _lerpTarget) / speed;

                _listContainerTransform.localPosition = Vector3.Lerp(_listContainerTransform.localPosition, _lerpTarget, t * Time.deltaTime);

                if (Vector3.Distance(_listContainerTransform.localPosition, _lerpTarget) < 0.001f)
                {
                    _listContainerTransform.localPosition = _lerpTarget;
                    _lerp = false;

                    UpdateScrollbar(LinkScrolbarSteps);
                }

                //change the info bullets at the bottom of the screen. Just for visual effect
                if (Vector3.Distance(_listContainerTransform.localPosition, _lerpTarget) < 10f)
                {
                    PageChanged(CurrentPage());
                }
            }

            if (_fastSwipeTimer)
            {
                _fastSwipeCounter++;
            }
        }

        private bool fastSwipe = false; //to determine if a fast swipe was performed


        //Function for switching screens with buttons
        public void NextScreen()
        {
            UpdateListItemPositions();

            if (CurrentPage() < _pages - 1)
            {
                int targetPage = Mathf.Min(_pages - 1, CurrentPage() + ItemsVisibleAtOnce);
                //_lerp = true;

                //_lerpTarget = _pageAnchorPositions[targetPage];
                TweenTo(_pageAnchorPositions[targetPage]);

                PageChanged(targetPage);
            }
        }

        //Function for switching screens with buttons
        public void PreviousScreen()
        {
            UpdateListItemPositions();
            
            if (CurrentPage() > 0)
            {
                int targetPage = Mathf.Max(0, CurrentPage() - ItemsVisibleAtOnce);
                //_lerp = true;

                //_lerpTarget = _pageAnchorPositions[targetPage];
                TweenTo(_pageAnchorPositions[targetPage]);

                PageChanged(targetPage);
            }
        }
        
        public void NextItem()
        {
            UpdateListItemPositions();

            if (CurrentPage() < _pages - 1)
            {
                //_lerp = true;
                //_lerpTarget = _pageAnchorPositions[CurrentPage() + 1];
                TweenTo(_pageAnchorPositions[CurrentPage() + 1]);

                PageChanged(CurrentPage() + 1);
            }
        }

        public void PreviousItem()
        {
            UpdateListItemPositions();

            if (CurrentPage() > 0)
            {
                //_lerp = true;
                //_lerpTarget = _pageAnchorPositions[CurrentPage() - 1];
                TweenTo(_pageAnchorPositions[CurrentPage() - 1]);

                PageChanged(CurrentPage() - 1);
            }
        }

        /// <summary>
        /// Пролистать скролл к определённой странице, на которой расположен элемент с позицией <see cref="position"/>
        /// </summary>
        /// <param name="position"></param>
        public void SpecificScreenCommand(int position)
        {
            UpdateListItemPositions();

            _moveSequence = DOTween.Sequence();
            
            var curPos = CurrentPage();

            var delta = position - curPos;
            if(delta == 0) 
                return;
            
            var iterations = Mathf.Abs(delta / ItemsVisibleAtOnce);
            _pageOnDragStart = curPos;

            // нужно скроллить вправо
            if (delta > 0)
            {
                for (int i = 0; i < iterations; i++)
                {
                    _moveSequence.AppendCallback(NextScreenCommand);
                    _moveSequence.AppendInterval(speed / 1000);
                    _moveSequence.AppendCallback(() => _pageOnDragStart += ItemsVisibleAtOnce);
                }
            }
            // нужно скроллить влево, добавляем одну дополнительную итерацию
            else
            {
                for (int i = 0; i < iterations + 1; i++)
                {
                    _moveSequence.AppendCallback(PrevScreenCommand);
                    _moveSequence.AppendInterval(speed / 1000);
                    _moveSequence.AppendCallback(() =>
                    {
                        _pageOnDragStart -= ItemsVisibleAtOnce;
                        if (_pageOnDragStart < ItemsVisibleAtOnce)
                            _pageOnDragStart = ItemsVisibleAtOnce;
                    });
                }
            }
        }

        //Because the CurrentScreen function is not so reliable, these are the functions used for swipes
        private void NextScreenCommand()
        {
            if (_pageOnDragStart < _pages - 1)
            {
                int targetPage = Mathf.Min(_pages - 1, _pageOnDragStart + ItemsVisibleAtOnce);
                //_lerp = true;

                //_lerpTarget = _pageAnchorPositions[targetPage];
                TweenTo(_pageAnchorPositions[targetPage]);

                PageChanged(targetPage);
            }
        }

        //Because the CurrentScreen function is not so reliable, these are the functions used for swipes
        private void PrevScreenCommand()
        {
            if (_pageOnDragStart > 0)
            {
                int targetPage = Mathf.Max(0, _pageOnDragStart - ItemsVisibleAtOnce);
                //_lerp = true;

                //_lerpTarget = _pageAnchorPositions[targetPage];
                TweenTo(_pageAnchorPositions[targetPage]);

                PageChanged(targetPage);
            }
        }


        //returns the current screen that the is seeing
        public int CurrentPage()
        {
            float pos;

            if (direction == ScrollDirection.Horizontal)
            {
                pos = _listContainerMaxPosition - _listContainerTransform.localPosition.x;
                pos = Mathf.Clamp(pos, 0, _listContainerSize);
            }
            else
            {
                pos = _listContainerTransform.localPosition.y - _listContainerMinPosition;
                pos = Mathf.Clamp(pos, 0, _listContainerSize);
            }

            float page = pos / ItemSize;

            return Mathf.Clamp(Mathf.RoundToInt(page), 0, _pages);
        }

        /// <summary>
        /// Added to provide a uniform interface for the ScrollBarHelper
        /// </summary>
        public void SetLerp(bool value)
        {
            _lerp = value;
        }

        public void ChangePage(int page)
        {
            if (0 <= page && page < _pages)
            {
                //_lerp = true;

               // _lerpTarget = _pageAnchorPositions[page];
               TweenTo(_pageAnchorPositions[page]);

                PageChanged(page);
            }
        }

        //changes the bullets on the bottom of the page - pagination
        private void PageChanged(int currentPage)
        {
            _startingPage = currentPage;

            if (NextButton)
            {
                NextButton.interactable = currentPage < _pages - 1;
                NextButton.gameObject.SetActive(_itemsCount > ItemsVisibleAtOnce);
            }

            if (PrevButton)
            {
                PrevButton.interactable = currentPage > 0;
                PrevButton.gameObject.SetActive(_itemsCount > ItemsVisibleAtOnce);
            }

            if (onPageChange != null)
            {
                onPageChange(currentPage);
            }
        }

        private void TweenTo(Vector2 position)
        {
            _lerpTarget = position;
            var s = Vector3.Distance(_lerpTarget, _listContainerTransform.localPosition) > ItemSize ? speed * ItemsVisibleAtOnce : speed;
            _moveTweener?.Kill();
            _moveTweener = _listContainerTransform.DOLocalMove(_lerpTarget, s).SetSpeedBased().OnComplete(() => 
                UpdateScrollbar(LinkScrolbarSteps)).OnUpdate(() =>
            {
                //change the info bullets at the bottom of the screen. Just for visual effect
                if (Vector3.Distance(_listContainerTransform.localPosition, _lerpTarget) < 10f)
                {
                    PageChanged(CurrentPage());
                }
            }).SetEase(Ease.OutCubic);
        }

        private void OnDisable()
        {
            if (_moveSequence != null)
            {
                _moveSequence.Kill();
                _moveTweener = null;
            }
        }

        #region Interfaces
        public void OnBeginDrag(PointerEventData eventData)
        {
            _scroll_rect.OnBeginDrag(eventData);
            
            _moveTweener?.Kill();
            UpdateScrollbar(false);

            _fastSwipeCounter = 0;
            _fastSwipeTimer = true;

            _positionOnDragStart = eventData.position;
            _pageOnDragStart = CurrentPage();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _scroll_rect.OnEndDrag(eventData);
            
            _startDrag = true;
            float change = 0;

            if (direction == ScrollDirection.Horizontal)
            {
                change = _positionOnDragStart.x - eventData.position.x;
            }
            else
            {
                change = -_positionOnDragStart.y + eventData.position.y;
            }

            if (UseFastSwipe)
            {
                fastSwipe = false;
                _fastSwipeTimer = false;

                if (_fastSwipeCounter <= _fastSwipeTarget)
                {
                    if (Math.Abs(change) > FastSwipeThreshold)
                    {
                        fastSwipe = true;
                    }
                }
                if (fastSwipe)
                {
                    if (change > 0)
                    {
                        NextScreenCommand();
                    }
                    else
                    {
                        PrevScreenCommand();
                    }
                }
                else
                {
                   // _lerp = true;
                   // _lerpTarget = _pageAnchorPositions[CurrentPage()];
                   TweenTo(_pageAnchorPositions[CurrentPage()]);
                }
            }
            else
            {
               // _lerp = true;
                //_lerpTarget = _pageAnchorPositions[CurrentPage()];
                TweenTo(_pageAnchorPositions[CurrentPage()]);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            _scroll_rect.OnDrag(eventData);
            _lerp = false;

            if (_startDrag)
            {
                OnBeginDrag(eventData);
                _startDrag = false;
            }
        }

        public void StartScreenChange() { }
        #endregion
    }
}