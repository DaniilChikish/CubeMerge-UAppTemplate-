using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Аннимация открытия/закрытия окна в правую часть экрана
    /// </summary>
    public class FlyRightWindowAnimationComponent : BaseFlyWindowAnimationComponent
    {
        protected override Vector3 OpenedPosition => Vector3.zero;
        protected override Vector3 ClosedPosition => Vector3.right * Screen.width;
    }
}