using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;
namespace UApp.Core.UI.Components
{
    public class SmoothSliderBar : HorizonProgressBar
    {
        [SerializeField] private Slider _sliderBar;
        [SerializeField, Range(0.0f, 5.0f)] private float _fillTweenDuration = 2.0f;
        [SerializeField] private Ease _fillTweenEaseType;
        private float _targetFill;
        private Tween _tween;
        public override float FillAmount
        {
            get
            {
                return Mathf.Clamp01(_targetFill);
            }
            set
            {
                _targetFill = value;
                UpdateFill();
            }
        }

        public int FillAmountViewPercentage
        {
            get
            {
                return Mathf.RoundToInt(_sliderBar.value * 100);
            }
        }

        private void UpdateFill()
        {
            FillToggle(_targetFill > 0);

            if (_tween != null)
                _tween.Kill();

            if (_fillTweenDuration > 0)
                _tween = _sliderBar.DOValue(_targetFill, _fillTweenDuration).SetEase(_fillTweenEaseType);
            else
                _sliderBar.value = _targetFill;
        }

        /// <summary>
        /// Отобразить/спрятать заполняшку в прогресс баре
        /// </summary>
        private void FillToggle(bool enable)
        {
            _sliderBar.gameObject.SetActive(enable);
        }

        public void SetFullBar(Action action, float duration)
        {
            FillAmount = 1.0f;
            _tween.Kill();
            _tween = null;
            _sliderBar
                .DOValue(_targetFill, duration)
                .SetEase(_fillTweenEaseType)
                .OnComplete(() =>
                {
                    action?.Invoke();
                });
        }
    }
}