using UApp.Core.UI.Components;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Наследует и расширяет логику <see cref="Toggle"/>
    /// Имеет поле с ключем идентификации который можно считать при изменении значения. 
    /// Имеет встроенное поле с локалью.
    /// </summary>
    public class HorizonToggle : Toggle, IGroupableToggleButton
    {
        [SerializeField] private BindLocale _lable;
        /// <summary>
        /// Идентификатор контроллера. Устанавливается при инициализации
        /// </summary>
        public string key { get; private set; }
        UnityEvent<bool> IGroupableToggleButton.onValueChanged { get => this.onValueChanged; }

        public void SetKey(string key)
        {
            this.key = key;
        }
        public void SetLocale(string localeKey)
        {
            _lable?.Localize(localeKey);
        }

        [ContextMenu("Setup")]
        private void Setup()
        {
            _lable = this.gameObject.GetComponentInChildren<BindLocale>(true);
            graphic = this.transform.Find("Background").Find("Checkmark").GetComponent<Image>();
        }
    }
}
