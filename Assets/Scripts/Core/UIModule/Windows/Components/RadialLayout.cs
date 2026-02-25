using NaughtyAttributes;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    public class RadialLayout : LayoutGroup
    {
        [SerializeField] private float _radius;
        [SerializeField] private bool _clockWise;
        [SerializeField, MinMaxSlider(0f, 360f)]
        private Vector2 _marginAngle = Vector2.up * 360;
        [ShowNativeProperty]
        private float WorkSone => _marginAngle.y - _marginAngle.x;
        [SerializeField] private bool _forceExpand;
        [ShowNativeProperty]
        private float ElementAngle
        {
            get
            {
                var firstshild = transform.GetComponentInChildren<LayoutElement>();
                return Mathf.Asin(((firstshild.preferredWidth + firstshild.preferredHeight) / 4) / _radius) * Mathf.Rad2Deg * 2;
            }
        }
        private float ClockSign => _clockWise ? -1 : 1;
        protected override void OnEnable() { base.OnEnable(); CalculateRadial(); }
        public override void SetLayoutHorizontal()
        {
        }
        public override void SetLayoutVertical()
        {
        }
        public override void CalculateLayoutInputVertical()
        {
            CalculateRadial();
        }
        public override void CalculateLayoutInputHorizontal()
        {
            CalculateRadial();
        }
#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            CalculateRadial();
        }
#endif
        void CalculateRadial()
        {
            m_Tracker.Clear();
            int activeChildCount = 0;
            for (int i = 0; i < transform.childCount; i++)
            {
                var child = transform.GetChild(i);
                if (child != null && child.gameObject.activeInHierarchy)
                {
                    activeChildCount++;
                }
            }

            if (activeChildCount == 0)
                return;

            float fOffsetAngle;
            if (_forceExpand || (WorkSone - (ElementAngle * activeChildCount) < -ElementAngle))
            {
                fOffsetAngle = WorkSone / (activeChildCount - 1) * ClockSign;
            }
            else
            {
                fOffsetAngle = ElementAngle * ClockSign;
            }
            float fAngle = _marginAngle.x * ClockSign - 180;
            for (int i = 0; i < transform.childCount; i++)
            {
                RectTransform child = (RectTransform)transform.GetChild(i);
                if (child != null && child.gameObject.activeInHierarchy)
                {
                    //Adding the elements to the tracker stops the user from modifiying their positions via the editor.
                    m_Tracker.Add(this, child,
                    DrivenTransformProperties.Anchors |
                    DrivenTransformProperties.AnchoredPosition |
                    DrivenTransformProperties.Pivot);
                    Vector3 vPos = new Vector3(Mathf.Cos(fAngle * Mathf.Deg2Rad), Mathf.Sin(fAngle * Mathf.Deg2Rad), 0);
                    child.localPosition = vPos * _radius;
                    //Force objects to be center aligned, this can be changed however I'd suggest you keep all of the objects with the same anchor points.
                    child.anchorMin = child.anchorMax = child.pivot = new Vector2(0.5f, 0.5f);
                    fAngle += fOffsetAngle;
                }
            }
        }
    }
}