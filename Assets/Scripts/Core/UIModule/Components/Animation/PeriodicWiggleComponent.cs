using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using NaughtyAttributes;
using UnityEngine;

namespace UApp.Core.UI.Components.Animation
{
    /// <summary>
    /// Компонент для периодического покачивания объекта
    /// В параметрах задается угол покачивания, длительность одного покачивания,
    /// кол-во покачиваний за один цикл, использование скейла и его настройка
    /// </summary>
    public class PeriodicWiggleComponent : PeriodicAnimationComponent
    {
        [SerializeField] private float _angle = 15;
        [SerializeField] private int _wiggleNumberPerCycle = 5;
        [SerializeField] private float _animationDuration = .15f;
        
        [Space] 
        [SerializeField] private bool _useScale = true;
        [SerializeField] 
        [ShowIf(nameof(_useScale))]
        private float _scaleFactor = 1.05f;

        private TweenerCore<Quaternion, Vector3, QuaternionOptions> _startTween;
        private TweenerCore<Quaternion, Vector3, QuaternionOptions> _loopTween;
        private TweenerCore<Vector3, Vector3, VectorOptions> _scaleTween;
        
        private Vector3 _defaultScale;

        protected override void Awake()
        {
            base.Awake();
            _defaultScale = transform.localScale;
        }

        protected override void StartCycle()
        {
            var halfDuration = _animationDuration * .5f;
            if(_useScale)
                _scaleTween = transform.DOScale(_defaultScale * _scaleFactor, halfDuration);
            _startTween = transform.DOLocalRotate(new Vector3(0, 0, _angle), halfDuration)
                .SetEase(Ease.OutSine)
                .OnComplete(() =>
                {
                    _loopTween = transform.DOLocalRotate(new Vector3(0, 0, -_angle), _animationDuration)
                        .SetEase(Ease.InSine)
                        .SetLoops(_wiggleNumberPerCycle - 1, LoopType.Yoyo)
                        .OnComplete(() =>
                        {
                            _startTween = transform.DOLocalRotate(Vector3.zero, _animationDuration).SetEase(Ease.InOutSine);
                            if(_useScale)
                                _scaleTween = transform.DOScale(_defaultScale, halfDuration);
                            timeoutObject = DOVirtual.DelayedCall(timeBetweenAnimationCycles, StartCycle);
                        });
                
                });
        }

        protected override void Stop()
        {
            base.Stop();
            
            transform.localRotation = Quaternion.Euler(new Vector3(0,0,0));
            transform.localScale = _defaultScale;
            _startTween?.Kill();
            _loopTween?.Kill();
            _scaleTween?.Kill();
        }
    }
}