using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Аннимация открытия/закрытия окна в вниз экрана
    /// </summary>
    public class FallDownWindowAnimationComponent : BaseFlyWindowAnimationComponent
    {
        protected override Vector3 OpenedPosition => Vector3.zero;
        protected override Vector3 ClosedPosition => Vector3.down * Screen.height;
    }
}