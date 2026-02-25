using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    public class BubbleFadeWindowAnimationComponent : BaseWindowAnimationComponent
    {
        protected override float DefaultOpenDuration => .6f;
        protected override float DefaultCloseDuration => .45f;
        protected override async UniTask AnimateOpenAsync()
        {            
            CanvasGroup.alpha = .3f;
            CanvasGroup.DOFade(1f, OpenDuration).SetEase(Ease.OutCubic).SetUpdate(true);

            CanvasGroup.transform.localScale = Vector3.one * .7f;
            await CanvasGroup.transform.DOScale(1, OpenDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetDelay( waitTimeBeforeStart )
                .AsyncWaitForCompletion();
        }

        protected override async UniTask AnimateCloseAsync(bool disable)
        {
            var fadeDelay = CloseDuration * .44f;

            CanvasGroup.DOFade(0, CloseDuration - fadeDelay).SetEase(Ease.InCubic).SetUpdate(true)
                .SetDelay(fadeDelay);

            await CanvasGroup.transform.DOScale(.7f, CloseDuration)
                .SetEase(Ease.InBack)
                .SetUpdate(true)
                .AsyncWaitForCompletion();

            if (disable)
                this.gameObject.SetActive(false);
        }

        public override void Reset()
        {
            CanvasGroup.alpha = 1;
            CanvasGroup.transform.localScale = Vector3.one;
        }
        public override void ForcedClose()
        {
            CanvasGroup.alpha = 0;
            transform.localScale = Vector3.one * 0.7f;
        }
    }
}