using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Аннимация открытия/закрытия элементов окна
    /// </summary>
    public abstract class BaseFlyWindowAnimationComponent : BaseWindowAnimationComponent
    {
        [Space]
        [Tooltip("Элемент должен быть открыт на старте окна. Иначе на старте моментально перейдет в закрытое состояние")]
        [SerializeField] protected bool openedByDefault;
        private Tween _tween;
        /// <summary>
        /// Указать позицию, где окно должно заспамится перед проигрыванием анимации
        /// </summary>
        // protected abstract Vector3 SpawnLocalPosition { get; }
        protected abstract Vector3 OpenedPosition { get; }
        protected abstract Vector3 ClosedPosition { get; }

        protected virtual void OnEnable()
        {
           if (!openedByDefault && animate.HasFlag(AnimationType.Open))
            CanvasGroup.transform.localPosition = ClosedPosition;     
        }
        protected override async UniTask AnimateOpenAsync()
        {
            if (_tween != null)
                _tween.Kill();    
            
            _tween = CanvasGroup.transform.DOLocalMove(OpenedPosition, OpenDuration)
                                       .SetEase(OpenAnimationCurve)
                                       .SetDelay(waitTimeBeforeStart);
            await _tween.AsyncWaitForCompletion();
            _tween = null;
        }

        protected override async UniTask AnimateCloseAsync(bool disable)
        {
            if (_tween != null)
                _tween.Kill();
            _tween = CanvasGroup.transform.DOLocalMove(ClosedPosition, CloseDuration)
                                       .SetEase(CloseAnimationCurve);
            await _tween.AsyncWaitForCompletion();
            _tween = null;

            if (disable)
                gameObject.SetActive(false);
        }

        public override void Reset()
        {
            if (openedByDefault)
                CanvasGroup.transform.localPosition = OpenedPosition;
            else
                CanvasGroup.transform.localPosition = ClosedPosition;
        }

        public override void ForcedOpen()
        {
                CanvasGroup.transform.localPosition = OpenedPosition;
        }
        public override void ForcedClose()
        {
            CanvasGroup.transform.localPosition = ClosedPosition;
        }
    }
}