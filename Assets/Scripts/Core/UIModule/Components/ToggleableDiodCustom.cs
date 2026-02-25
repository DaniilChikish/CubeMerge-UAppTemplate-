using UApp.Core.UI.Components.Statemachine;
using System;
using System.Collections.Generic;

namespace UApp.Core.UI.Components
{
    [System.Serializable]
    /// <summary>
    /// Реализованный булевый переключатель Toggle от BaseStatesChangeCustomActions,
    /// позволяющий удобно сэтапить делегаты-действия
    /// </summary>
    public class ToggleableDiodCustom : BaseStatesChangeCustomActions<bool, bool>
    {
        /// <summary>
        /// Засэтапить делегаты-действия при сменах состояний
        /// </summary>
        public ToggleableDiodCustom SetupStatesActions(Action<bool> onStateOn, Action<bool> onStateOff, bool defaultState = false)
        {
            UpdateKeysStates(new bool[] { false, true});
            if(defaultState)
                SetState(defaultState, true);
            SetupActions(new List<Action<bool>>() { onStateOff, onStateOn  });
            return this;
        }
    }
}