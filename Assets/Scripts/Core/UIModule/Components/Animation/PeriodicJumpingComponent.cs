using System;
using DG.Tweening;
using UnityEngine;

namespace UApp.Core.UI.Components.Animation
{
    /// <summary>
    /// Компонент для периодического подпрыгивания объекта
    /// В параметрах задается высота прыжка, длительность одного прыжка, кол-во прыжков за один цикл
    /// </summary>
    public class PeriodicJumpingComponent : PeriodicAnimationComponent
    {
        [SerializeField] private AnimationCurve _positionEasingCurve;
        [SerializeField] private AnimationCurve _scaleCurve;
        
        [Space]
        [Tooltip("In seconds")]
        [SerializeField] private float _jumpDuration = 5;
        [SerializeField] private float _jumpHeight = 20;
        [SerializeField] private int _jumpNumbersPerCycle = 3;
        
        private Sequence _seq;

        protected override void StartCycle()
        {
            var valueTo = startPos.y + _jumpHeight;
            var t = transform.DOLocalMoveY(valueTo, _jumpDuration)
                .SetEase(_positionEasingCurve);

            _seq = DOTween.Sequence()
                .Append(t)
                .OnUpdate(() =>
                {
                    var perc = t.ElapsedPercentage();
                    var scale = _scaleCurve.Evaluate(perc);
                    transform.localScale = new Vector3(1, scale, 1);
                })
                .SetLoops(_jumpNumbersPerCycle + 3, LoopType.Yoyo)
                .OnComplete(() =>
                {
                    transform.DOScale(Vector3.one, .1f).SetEase(Ease.OutSine);
                    timeoutObject = DOVirtual.DelayedCall(timeBetweenAnimationCycles, StartCycle);
                });
        }
        
        protected override void Stop()
        {
            base.Stop();
            _seq?.Kill();
            transform.localPosition = startPos;
            transform.localScale = Vector3.one;
        }
    }
}