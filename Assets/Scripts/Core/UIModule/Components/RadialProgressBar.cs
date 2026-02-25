using UApp.Core.UI.Components;
using NaughtyAttributes;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Client.UI.Components
{
    [RequireComponent(typeof(Image))]
    public class RadialProgressBar : HorizonProgressBar
    {
        [SerializeField, ReadOnly] Image _barFill;
        [SerializeField,MinMaxSlider(0,1)] Vector2 _margin = Vector2.up;
        [SerializeField, Range(0f, 1f), Label("Value")] float _editorValue = 0;
        public override float FillAmount
        {
            get
            {
                return (_barFill.fillAmount - _margin.x) / ((1 - _margin.x) * _margin.y);
            }
            set
            {
                _barFill.fillAmount = _margin.x + ((1 - _margin.x ) * value * _margin.y);
            }
        }
        private void Reset()
        {
            _barFill = this.GetComponent<Image>();
        }

        private void OnValidate()
        {
            FillAmount = _editorValue;
        }
    }
}
