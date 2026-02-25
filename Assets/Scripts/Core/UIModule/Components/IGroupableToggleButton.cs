using UnityEngine;
using UnityEngine.Events;

namespace UApp.Core.UI.Components
{
    public interface IGroupableToggleButton
    {
        GameObject gameObject { get; }
        string key { get; }
        bool isOn { get; set; }
        UnityEvent<bool> onValueChanged { get; }
        void SetIsOnWithoutNotify(bool value);
        void SetKey(string key);
        void SetLocale(string localeKey);
    }
}
