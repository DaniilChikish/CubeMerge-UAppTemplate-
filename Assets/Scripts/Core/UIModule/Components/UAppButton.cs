using UApp.Core.Main.Interfaces;
using UApp.Core.UI.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Усовершенствованная кнопка.
    /// В отличии от стандартной кнопки при взаимодействии с ней может затемнять не 1 Graphic а сколько угодно
    /// В отличии от стандартной кнопки варианты анимации ограничены толька цветом
    /// Наследует интерфейс <see cref="IUITutorialTarget"/> для того чтоб кнопку можно было подсветить туториалом без лишних телодвижений
    /// </summary>
    public class UAppButton : Button, IUITutorialTarget
    {
        [SerializeField] protected SoundTypeEvent soundTypeEvent = SoundTypeEvent.ButtonClick;
        [SerializeField] protected string nameSound;
        
        /// <summary>
        /// Графика которая будет анимироватся при взаимодействии с кнопкой
        /// </summary>
        [SerializeField] private List<Graphic> _graphics;
        [SerializeField] private bool _isMutedDefaultClick;
        [SerializeField] private string _overridedClickSound;
        [Inject]
        private IUISoundAdapter soundAdapter;

        public string Key => this.gameObject.name;
        public RectTransform Rect => this.transform as RectTransform;
        public Vector2 PositionOffset => Vector2.zero;
        public Vector2 SizeOffset => Vector2.zero;
        public bool IsSquare => true;
        public bool UpdatePosition => true;
        public Action OnClick => onClick.Invoke;
        public Action OnSelect => null;
        public virtual Action OnTouchDown => OnPointerDown;
        public void Highlight(bool enable) { }
        public void SetInteractable(bool enable)
        { 
            this.interactable = enable;
        }
        public SoundTypeEvent SoundTypeEvent => soundTypeEvent;

        public string NameSound => nameSound;

        public IUISoundAdapter SoundAdapter
        {
            get => soundAdapter;
            set => soundAdapter = value;
        }

        protected override void Awake()
        {
            base.Awake();
            if (_graphics == null)
                SetGraphics();
        }
        /// <summary>
        /// Засетить в m_graphics всю графику дочернюю от кнопки
        /// </summary>
        public void SetGraphics()
        {
            _graphics = new List<Graphic>(gameObject.GetComponentsInChildren<Graphic>(true));
        }

        protected SelectionState GetSelectionState()
        {
            return currentSelectionState;
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
        }

        protected virtual void OnPointerDown()
        {
            if (!_isMutedDefaultClick && soundAdapter != null && soundTypeEvent != SoundTypeEvent.None)
            {
                if (soundTypeEvent == SoundTypeEvent.Other)
                {
                    soundAdapter.PlaySoundOther(nameSound);
                }
                else
                {
                    soundAdapter.PlaySoundButton(soundTypeEvent.ToString());
                }
            }
        }
    }
}