using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Аннимация открытия/закрытия окна в левую часть экрана
    /// </summary>
    public class FlyLeftWindowAnimationComponent : BaseFlyWindowAnimationComponent
    {
        protected override Vector3 OpenedPosition => Vector3.zero;
        protected override Vector3 ClosedPosition => Vector3.left * Screen.width;
    }
}