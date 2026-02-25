using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

namespace UApp.Core.UI.HUD
{
    public class FadeHudGroup : BaseHudGroup
    {
        private Dictionary<string, CanvasGroup> _childElements = new Dictionary<string, CanvasGroup>();

        private void Awake()
        {
            foreach (Transform child in transform)
            {
                var image = child.gameObject.AddComponent<CanvasGroup>();
                if (image == null)
                    continue;

                _childElements.Add(child.gameObject.name, image);
            }
        }

        public override void Hide(List<string> except, bool animate = true, float delay = 0)
        {
            DoKillAll();

            foreach (var element in _childElements)
            {
                var alpha = except != null && except.Contains(element.Key) ? 1 : 0;

                element.Value.blocksRaycasts = false;
                element.Value.interactable = false;

                if (animate)
                {
                    element.Value.DOFade(alpha, .5f)
                        .SetDelay(delay)
                        .OnComplete(() => element.Value.gameObject.SetActive(false));
                }
                else
                {
                    element.Value.alpha = alpha;
                    element.Value.gameObject.SetActive(false);
                }
            }
        }

        public override void Show(bool interactable)
        {
            DoKillAll();

            foreach (var element in _childElements)
            {
                element.Value.gameObject.SetActive(true);
                element.Value.DOFade(1, .5f).OnComplete(() =>
                {
                    element.Value.blocksRaycasts = true;
                    element.Value.interactable = interactable;
                });
            }
            //this.gameObject.transform.DOMove(Vector3.zero, 1);
        }

        private void DoKillAll()
        {
            foreach (var element in _childElements)
            {
                element.Value.DOKill();
            }
        }
    }
}