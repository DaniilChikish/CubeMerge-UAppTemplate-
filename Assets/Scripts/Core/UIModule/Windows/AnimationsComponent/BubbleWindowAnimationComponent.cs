using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Аннимация открытия/закрытия окна с эффектом бампа
    /// </summary>
    public class BubbleWindowAnimationComponent : BaseWindowAnimationComponent
    {
        [SerializeField] private float _closedScale = 0;


        public override void Reset()
        {
            CanvasGroup.transform.localScale = Vector3.one;
        }

        [SerializeField] private float _openedScale = 0;
        protected override async UniTask AnimateOpenAsync()
        {
            // Скорость проигрывания аннимации открытия окна           
            CanvasGroup.transform.localScale = Vector3.one*_openedScale;
            
            await CanvasGroup.transform.DOScale(1, OpenDuration)
                .SetEase(OpenAnimationCurve)
                .SetDelay(waitTimeBeforeStart)
                .AsyncWaitForCompletion();
        }

        protected override async UniTask AnimateCloseAsync(bool disable)
        {
            await CanvasGroup.transform.DOScale(_closedScale, CloseDuration)
                .SetEase(CloseAnimationCurve)
                //.SetUpdate(true)
                .AsyncWaitForCompletion();

            if (disable)
                this.gameObject.SetActive(false);
        }

        public override void ForcedClose()
        { 
            CanvasGroup.transform.localScale = Vector3.zero;
        }
    }
}