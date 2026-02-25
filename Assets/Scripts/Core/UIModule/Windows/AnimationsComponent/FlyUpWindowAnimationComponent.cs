using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Аннимация открытия/закрытия окна в верх экрана
    /// </summary>
    public class FlyUpWindowAnimationComponent : BaseFlyWindowAnimationComponent
    {
        protected override Vector3 OpenedPosition => Vector3.zero;
        protected override Vector3 ClosedPosition => Vector3.up * Screen.height;
    }
}