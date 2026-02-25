using UApp.Core.Main.Interfaces;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    [System.Serializable]
    public class ButtonToggleState : ISetState<bool>
    {
        [SerializeField] private Button _button;

        public void SetState(bool setState, bool isForcibly = false)
        {
            _button.interactable = setState;
        }
    }
}