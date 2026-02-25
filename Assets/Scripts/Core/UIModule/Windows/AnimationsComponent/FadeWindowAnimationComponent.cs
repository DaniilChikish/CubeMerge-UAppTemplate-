using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    public class FadeWindowAnimationComponent : BaseWindowAnimationComponent
    {
        protected override async UniTask AnimateOpenAsync()
        {
            CanvasGroup.transform.localScale = Vector3.one;

            CanvasGroup.alpha = 0;
            
            await UniTask.Delay(TimeSpan.FromSeconds(waitTimeBeforeStart));
            
            var tweener = CanvasGroup.DOFade(1f, OpenDuration).SetEase(Ease.OutCubic).SetUpdate(true);
            await tweener.AsyncWaitForCompletion();
        }

        protected override async UniTask AnimateCloseAsync(bool disable)
        {
            var fadeDelay = CloseDuration * 0.5f;

            var tweener = CanvasGroup.DOFade(0f, CloseDuration - fadeDelay).SetEase(Ease.InCubic).SetUpdate(true)
                .SetDelay(fadeDelay);
            await tweener.AsyncWaitForCompletion();

            if (disable)
                gameObject.SetActive(false);
        }

        public override void Reset()
        {
            CanvasGroup.alpha = 1;
        }
        public override void ForcedClose()
        {
            CanvasGroup.alpha = 0;
        }
    }
}