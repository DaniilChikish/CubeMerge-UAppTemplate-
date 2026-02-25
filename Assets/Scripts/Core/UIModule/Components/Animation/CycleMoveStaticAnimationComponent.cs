using System.Collections;
using UnityEngine;
using Utility;

namespace UApp.Core.UI.Components.Animation
{
    public class CycleMoveStaticAnimationComponent : BaseStaticAnimationComponent
    {
        [SerializeField] private Transform _obj;
        [SerializeField] private Transform _startAnchor;
        [SerializeField] private Transform _endAnchor;
        [SerializeField] private float _period;

        public float Period { get => _period; set => _period = value; }

        protected override IEnumerator MainRoutine()
        {
            do
            {
                _obj.localPosition = _startAnchor.localPosition;
                yield return AnimationRoutine.LinearMove(_obj, _startAnchor.localPosition, _endAnchor.localPosition, Period, null);
            } while (this.isActiveAndEnabled);
        }
    }
}
