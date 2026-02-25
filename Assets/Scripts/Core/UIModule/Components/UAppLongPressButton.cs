using System;
using System.Collections;
using UApp.Core.Main.Interfaces;
using UApp.Core.UI.Interfaces;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Класс добавляет к обычному функционалу стандаотной кнопки поведение долгого нажатия
    /// Продолжительность нажатия задается в параметре
    /// </summary>
    public class UAppLongPressButton : Button, IUITutorialTarget
    {
        [SerializeField] protected SoundTypeEvent soundTypeEvent;
        [SerializeField] protected string nameSound;
        
        [Header("Продолжительность нажатия")]
        [SerializeField] protected float longPressDuration = 0.9f;
        [Inject] private IUISoundAdapter _soundAdapter;
        public ButtonClickedEvent onLongPress { get; } = new ButtonClickedEvent();
        public ButtonClickedEvent onTouchDown { get; } = new ButtonClickedEvent();

        private bool _handled;
        private bool _pressed;
        private float _pressedTime;
        
        private Coroutine _tickRoutine;

        public SoundTypeEvent SoundTypeEvent => soundTypeEvent;

        public string NameSound => nameSound;

        string IUITutorialTarget.Key => this.name;

        RectTransform IUITutorialTarget.Rect => (RectTransform)this.transform;

        Vector2 IUITutorialTarget.PositionOffset => Vector2.zero;

        Vector2 IUITutorialTarget.SizeOffset => Vector2.zero;

        bool IUITutorialTarget.IsSquare => false;

        bool IUITutorialTarget.UpdatePosition => false;

        Action IUITutorialTarget.OnClick => onClick.Invoke;

        Action IUITutorialTarget.OnSelect => null;

        Action IUITutorialTarget.OnTouchDown => onTouchDown.Invoke;

        protected override void OnDestroy()
        {
            base.OnDestroy();
            TryStopTick();
        }

        public override void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            
            TryStopTick();
            _pressed = false;
            if(_handled && currentSelectionState != SelectionState.Normal)
                DoStateTransition(SelectionState.Normal, false);
        }
        
        public override void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
        {
            base.OnPointerDown(eventData);

            if (eventData.button != UnityEngine.EventSystems.PointerEventData.InputButton.Left)
                return;
            
            TryStopTick();

            _pressed = true;
            _handled = false;
            _pressedTime = Time.realtimeSinceStartup;
            _tickRoutine = StartCoroutine(StartTick());
        }
        
        public override void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            
            TryStopTick();
            _pressed = false;
        }
        
        public override void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData)
        {
            TryStopTick();
            if (!_handled)
                base.OnPointerClick(eventData);
            if (soundTypeEvent != SoundTypeEvent.None)
            {
                if (soundTypeEvent == SoundTypeEvent.Other)
                {
                    _soundAdapter.PlaySoundOther(nameSound);
                }
                else
                {
                    _soundAdapter.PlaySoundButton(soundTypeEvent.ToString());
                }
            }
        }

        private IEnumerator StartTick()
        {
            yield return null;

            if (_pressed && Time.realtimeSinceStartup - _pressedTime >= 0.5f)
            {
                onTouchDown.Invoke();
            }

            if (_pressed && Time.realtimeSinceStartup - _pressedTime >= longPressDuration)
            {
                _pressed = false;
                _handled = true;
                onLongPress.Invoke();
                StopCoroutine(_tickRoutine);
                yield break;
            }


            yield return StartTick();
        }
        
        private void TryStopTick()
        {
            if(_tickRoutine != null)
                StopCoroutine(_tickRoutine);
        }

        void IUITutorialTarget.Highlight(bool enable)
        {
            throw new NotImplementedException();
        }

        void IUITutorialTarget.SetInteractable(bool enable)
        {
            throw new NotImplementedException();
        }
    }
}