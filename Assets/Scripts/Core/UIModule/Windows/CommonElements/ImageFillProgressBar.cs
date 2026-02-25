using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using NaughtyAttributes;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    public class ImageFillProgressBar : HorizonProgressBar
    {
        [SerializeField] private Image _fillImage;
        [SerializeField] private bool _smooth = true;
        [EnableIf("_smooth")]
        [SerializeField, Range(0.0f, 5.0f)] private float _fillTweenDuration = 0.2f;
        [EnableIf("_smooth")]
        [SerializeField] private Ease _fillTweenEaseType;
        private float _fillAmount;
        private TweenerCore<float, float, FloatOptions> _tween;

        public override float FillAmount
        {
            get
            {
                return _fillAmount;
            }
            set
            {
                _fillAmount = value;
                if (_smooth)
                {
                    FillTween();
                }
                else
                {
                    _fillImage.fillAmount = _fillAmount;
                }
            }
        }
        private void FillTween()
        {
            if (_tween != null)
                _tween.Kill();

            _tween = _fillImage.DOFillAmount(_fillAmount, _fillTweenDuration).SetEase(_fillTweenEaseType);
        }
    }
}
