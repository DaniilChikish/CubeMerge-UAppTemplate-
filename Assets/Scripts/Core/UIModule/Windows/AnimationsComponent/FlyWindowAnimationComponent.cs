using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    public class FlyWindowAnimationComponent : BaseFlyWindowAnimationComponent
    {
        [Tooltip("Открытая позиция это текущая")]
        [SerializeField] private RectTransform _closedPositionAnchor;

        private Vector3 _openedPosition;
        protected override Vector3 OpenedPosition => _openedPosition;

        private Vector3 _closedPosition;
        protected override Vector3 ClosedPosition => _closedPosition;
        protected void Awake()
        {
            _openedPosition = CanvasGroup.transform.localPosition;
            _closedPosition = _closedPositionAnchor.localPosition;
        }
    }
}
