using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace UApp.Core.UI.Components.Animation
{
    /// <summary>
    /// Компонент для периодического перемещения объекта вправо/влево или вверх/вниз
    /// В параметрах задается направление перемещения, величина сдвига, кол-во перемещений за один цикл
    /// </summary>
    public class PeriodicDisplacementComponent : PeriodicAnimationComponent
    {
        private enum Direction
        {
            Vertical,
            Horizontal
        }

        [Space]
        [SerializeField] private Direction _direction = Direction.Horizontal;
        [SerializeField] private float _offset = 10;
        [SerializeField] private int _moveNumberPerCycle = 3;
        
        private TweenerCore<Vector3, Vector3, VectorOptions> _startTween;
        private TweenerCore<Vector3, Vector3, VectorOptions> _loopTween;

        protected override void StartCycle()
        {
            if (_direction == Direction.Horizontal)
            {
                var min = startPos.x - _offset;
                var max = startPos.x + _offset;
                _startTween = transform.DOLocalMoveX(min, .3f)
                    .SetEase(Ease.OutSine)
                    .OnComplete(() =>
                    {
                        _loopTween = transform.DOLocalMoveX(max, .6f)
                            .SetEase(Ease.InOutSine)
                            .SetLoops(_moveNumberPerCycle - 1, LoopType.Yoyo)
                            .OnComplete(() =>
                            {
                                _startTween = transform.DOLocalMoveX(startPos.x, .6f).SetEase(Ease.InOutSine);
                                timeoutObject = DOVirtual.DelayedCall(timeBetweenAnimationCycles, StartCycle);
                            });

                    });
            }
            else
            { 
                var min = startPos.y - _offset;
                var max = startPos.y + _offset;
                _startTween = transform.DOLocalMoveY(min, .3f)
                    .SetEase(Ease.OutSine)
                    .OnComplete(() =>
                    {
                        _loopTween = transform.DOLocalMoveY(max, .6f)
                            .SetEase(Ease.InOutSine)
                            .SetLoops(_moveNumberPerCycle - 1, LoopType.Yoyo)
                            .OnComplete(() =>
                            {
                                _startTween = transform.DOLocalMoveY(startPos.y, .6f).SetEase(Ease.InOutSine);
                                timeoutObject = DOVirtual.DelayedCall(timeBetweenAnimationCycles, StartCycle);
                            });

                    });
            }
        }

        protected override void Stop()
        {
            base.Stop();
            _startTween?.Kill();
            _loopTween?.Kill();
            transform.localPosition = startPos;
        }
    }
}