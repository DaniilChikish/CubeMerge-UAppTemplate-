using DG.Tweening;
using System.Linq;
using UnityEngine;

namespace UApp.Core.UI.Components.Animation
{
    class PointerTapAnimationComponent : MonoBehaviour, IAnimationComponent
    {
        [SerializeField] private Transform _movableBody;
        [SerializeField] private Transform _scalebleBody;
        [SerializeField] private ParticleSystem _ringVFX;
        [SerializeField] private AnimationCurve _positionEasingCurve;
        [SerializeField] private AnimationCurve _scaleCurve;
        [SerializeField] private float _oneSwingDuration;
        [SerializeField] private Vector3 _offset;
        [SerializeField] private bool _playOnEnable;

        private Sequence _seq;
        private Vector3 _startPosition;

        private void Awake()
        {
            _startPosition = Vector3.zero + _offset;
        }

        private void OnEnable()
        {
            if (_playOnEnable)
                Play();
        }

        public void Play()
        {
            Stop();
            _movableBody.transform.localPosition = _startPosition;
            _seq = DOTween.Sequence();

            _seq
                .Append(_movableBody.transform.DOLocalMove(Vector3.zero, _oneSwingDuration).SetEase(_positionEasingCurve))
                .Append(_scalebleBody.transform.DOScale(Vector3.one * 0.85f, 0.25f).SetEase(Ease.InQuad).OnComplete(_ringVFX.Play))
                .Append(_scalebleBody.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutQuad))
                .Append(_movableBody.transform.DOLocalMove(_startPosition, _oneSwingDuration).SetEase(_positionEasingCurve))
                .SetLoops(-1, LoopType.Restart)
                .Play();
        }

        public void Stop()
        {
            _seq?.Kill();
        }

        private void OnDestroy()
        {
            Stop();
        }
    }
}