using DG.Tweening;
using UnityEngine;

namespace UApp.Core.UI.Components.Animation
{
    /// <summary>
    /// компонент для отображения анимации покачивания указателя в направлении таргета
    /// можно настраивать сдвиг (амплитуду) указателя, коэффициент его "сжимания" при приближении к таргету
    /// накидывается на вложенный в контейнер указателя gameObject, так чтобы родительский контейнер можно было крутить,
    /// меняя направление, а сам указатель-view при этом двигается всегда в направлении forward
    /// </summary>
    public class PointerSwingAnimationComponent : MonoBehaviour, IAnimationComponent
    {
        [SerializeField] private Transform _movableBody;
        [SerializeField] private Transform _scalebleBody;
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
            if(_playOnEnable)
                Play();
        }

        public void Play()
        {
            Stop();
            _movableBody.transform.localPosition = _startPosition;
            var t = _movableBody.transform.DOLocalMove(Vector3.zero, _oneSwingDuration)
                .SetEase(_positionEasingCurve);
            
            _seq = DOTween.Sequence()
                .Append(t)
                .OnUpdate(() =>
                {
                    var perc = t.ElapsedPercentage();
                    var scale = _scaleCurve.Evaluate(perc);
                    _scalebleBody.transform.localScale = new Vector3(1, scale, 1);
                })
                .SetLoops(-1, LoopType.Yoyo);
        }

        public void Stop()
        {
            _seq?.Kill();
        }

        private void OnDisable()
        {
            Stop();
        }
    }
}