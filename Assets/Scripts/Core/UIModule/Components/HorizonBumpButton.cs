using DG.Tweening;
using NaughtyAttributes;
using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace UApp.Core.UI.Components
{
    public class HorizonBumpButton : UAppButton, IScalableButton
    {
        /// <summary>
        /// Состояния проигрывания аннимации
        /// </summary>
        private enum StateAnimation
        {
            StopUp,
            PlayingDown,
            StopDown,
            PlayingUp
        }

        [SerializeField] private Transform m_container;

        private Vector3 m_normalScale;
        public Vector3 NormalStateScale => m_normalScale;

        [SerializeField] private bool m_useCustomDownScale;
        [SerializeField] [ShowIf("m_useCustomDownScale")] 
        private Vector2 m_downScale = new Vector2(0.93f, 0.93f);
        
        [SerializeField] private bool m_useCustomBeginTime;
        [SerializeField] [ShowIf("m_useCustomBeginTime")] 
        private float m_beginTime = 0.25f;
        
        [SerializeField] private bool m_useCustomAnimationDown;
        [SerializeField] [ShowIf("m_useCustomAnimationDown")] 
        private AnimationCurve m_animationDownCurve = AnimationCurve.Linear(0, 0, 1, 1);
        
        [SerializeField] private bool m_useCustomEndTime;
        [SerializeField] [ShowIf("m_useCustomEndTime")] 
        private float m_endTime = 0.25f;

        [SerializeField] private bool m_useCustomAnimationUp;
        [SerializeField] [ShowIf("m_useCustomAnimationUp")]
        private AnimationCurve m_animationUpCurve = AnimationCurve.Linear(0, 0, 1, 1);

        private StateAnimation _animationState;
        private Sequence _sequenceAnimation;
        private bool _wereTouchUp;

        public override Action OnTouchDown => () =>
        {
            OnPointerDown();
            OnPointerUp();
        };

        protected override void Awake()
        {
            base.Awake();
            if (m_container == null)
            {
                m_container = transform;
            }
            m_normalScale = m_container.localScale;
            _animationState = StateAnimation.StopUp;
        }

        public void KillScaleAndResetState()
        {
            if (_sequenceAnimation == null) 
                return;
            _sequenceAnimation.Kill();
            m_container.localScale =  m_normalScale;
            _animationState = StateAnimation.StopUp;
            _sequenceAnimation = null;
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            switch (state)
            {
                case SelectionState.Pressed:
                    OnPointerDown();
                    break;   
                
                case SelectionState.Selected:
                case SelectionState.Disabled:
                case SelectionState.Normal:
                    OnPointerUp();
                    break;
            }
        }

        /// <summary>
        /// Игрок удерживает нажатие на коллайдер
        /// </summary>
        protected override void OnPointerDown()
        {
            if (_animationState != StateAnimation.StopUp) {
                return;
            }
            _wereTouchUp = false;
            base.OnPointerDown();
            PlayAnimationDown();
        }
        
        /// <summary>
        /// Проиграть аннимацию нажатия
        /// </summary>
        protected virtual void PlayAnimationDown()
        {
            if (_sequenceAnimation != null)
            {
                _sequenceAnimation.Kill();
                _sequenceAnimation = null;
            }

            _animationState = StateAnimation.PlayingDown;
            m_container.localScale = m_normalScale;
            AnimationCurve animCurve;
            
            if ( m_useCustomAnimationDown )
            {
                // проиграть ручную настройку анимации открытия окна
                animCurve = m_animationDownCurve;    
            }
            else
            {
                // проиграть заскриптованую анимации открытия окна
                animCurve = new AnimationCurve(new Keyframe(0f, 0.9865349f, -0.8915001f, -0.8915001f),
                    new Keyframe(1.2697599f, 2.0306368f, 0.049850076f, 0.049850076f),
                    new Keyframe(2.6046143f, 0.7209424f, -0.10600545f, -0.10600545f),
                    new Keyframe(3.2935402f, 0.98500997f, 0.17003182f, 0.17003182f));
            }
            
            float scaleX = m_normalScale.x * (m_useCustomDownScale ? m_downScale.x : 0.93f);
            float scaleY = m_normalScale.x * (m_useCustomDownScale ? m_downScale.y : 0.93f);
            float time = m_useCustomBeginTime ? m_beginTime : 0.15f;
            _sequenceAnimation = DOTween.Sequence()
                .Append(m_container
                    .DOScale(new Vector3(scaleX, scaleY, m_normalScale.z), time)
                    .SetEase(animCurve));
                
            _sequenceAnimation.OnComplete( OnEndAnimationDown ); 
        }
        
        /// <summary>
        /// Аннимация PlayingDown доигралась до конца
        /// </summary>
        private void OnEndAnimationDown()
        {
            _animationState = StateAnimation.StopDown;

            if (_wereTouchUp)
            {
                PlayAnimationUp();
            }
        }

        /// <summary>
        /// Игрок отпустил зажатие коллайдера
        /// </summary>
        private void OnPointerUp()
        {
            if (_animationState == StateAnimation.StopDown)
            {
                // проиграть аннимацию отпускания кнопки PlayingUp
                PlayAnimationUp();
            }
            else
            {
                // дождатся окончания проигрывания аннимации PlayingDown, и запустить аннимацию PlayingUp
                _wereTouchUp = true;
            }
        }

        /// <summary>
        /// Проиграть аннимацию, когда кнопка была отжата
        /// </summary>
        protected virtual void PlayAnimationUp()
        {
            if (_sequenceAnimation != null)
            {
                _sequenceAnimation.Kill();
                _sequenceAnimation = null;
            }

            _animationState = StateAnimation.PlayingUp;
            AnimationCurve animCurve;
            
            if ( m_useCustomAnimationUp )
            {
                // проиграть ручную настройку анимации открытия окна
                animCurve = m_animationUpCurve;    
            }
            else
            {
                // проиграть заскриптованую анимации открытия окна
                animCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f),
                    new Keyframe(0.3939215f, 1.0899429f, 0.52311337f, 0.52311337f),
                    new Keyframe(1f, 1f, 2.6497338f, 2.6497338f));
            }
            
            var time = m_useCustomEndTime ? m_endTime : 0.25f;
            var scale = m_normalScale;
            _sequenceAnimation = DOTween.Sequence()
                .Append(m_container
                    .DOScale(scale, time)
                    .SetEase(animCurve));
                
            _sequenceAnimation.OnComplete( OnEndAnimationUp ); 
        }

        private void OnEndAnimationUp()
        {
            _animationState = StateAnimation.StopUp;
        }
    }
}

