using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    public class UiTabElement : BaseUiTabElement
    {
        [SerializeField] protected GameObject activeView;
        [SerializeField] protected GameObject notActiveView;

        public override void Activate()
        {
            notActiveView.SetActive(false);
            activeView.SetActive(true);
        }

        public override void Deactivate()
        {
            activeView.SetActive(false);
            notActiveView.SetActive(true);
        }
    }
}