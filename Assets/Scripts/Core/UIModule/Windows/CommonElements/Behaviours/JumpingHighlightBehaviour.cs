using DG.Tweening;
using UnityEngine;

namespace UApp.Core.UI.Windows.Behaviours
{
    /// <summary>
    /// Повечедние для выделенного айтема, при котором он мягко подпрыгивает
    /// </summary>
    public class JumpingHighlightBehaviour : MonoBehaviour, IHighlightBehaviour
    {
        [SerializeField] private AnimationCurve _positionEasingCurve;
        [SerializeField] private AnimationCurve _scaleCurve;
        [SerializeField] private float _oneJumpDuration;
        [SerializeField] private float _offsetDistance;
        
        private Sequence _seq;
        private Vector3 _startPosition;
        
        private void Awake()
        {
            _startPosition = transform.localPosition;
        }
        
        public void Highlight(bool enabled)
        {
            if(enabled)
                Play();
            else
                Stop();
        }
        
        private void Play()
        {
            var t = transform.DOLocalMoveY(_offsetDistance, _oneJumpDuration)
                .SetEase(_positionEasingCurve);
            
            _seq = DOTween.Sequence()
                .Append(t)
                .OnUpdate(() =>
                {
                    var perc = t.ElapsedPercentage();
                    var scale = _scaleCurve.Evaluate(perc);
                    transform.localScale = new Vector3(scale, scale, 1);
                })
                .SetLoops(-1, LoopType.Yoyo);
        }

        private void Stop()
        {
            if (_seq != null)
            {
                _seq.Kill();
                _seq = null;
            }
            if(transform != null)
                transform.localPosition = _startPosition;
        }

        private void OnDestroy()
        {
            if (_seq != null)
            {
                _seq.Kill();
                _seq = null;
            }
        }
    }
}