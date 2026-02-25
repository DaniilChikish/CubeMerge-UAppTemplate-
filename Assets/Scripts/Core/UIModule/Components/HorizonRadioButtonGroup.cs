using System;
using System.Collections.Generic;
using UnityEngine.UI;
using Utility.Extensions;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Наследует <see cref="ToggleGroup"/>, работает как rabiobutton.
    /// Предназначен для работы с контроллерами <see cref="IGroupableToggleButton"/>,
    /// использование других контроллеров типа <see cref="Toggle"/> приведет к ошибке.
    /// </summary>
    public class HorizonRadioButtonGroup : ToggleGroup
    {
        Action<string> _onSetOn;

        /// <summary>
        /// Инициализация контроллеров <see cref="IGroupableToggleButton"/>
        /// </summary>
        /// <param name="keys">Ключи идентификации для каждого IGroupableToggleButton</param>
        /// <param name="locales">Локали</param>
        /// <param name="onValueChange">Колбек. Вызывается когда один из IGroupableToggleButton взводится в true и передает его ключ</param>
        public void Intitialize(IList<string> keys, IList<string> locales, Action<string> onValueChange)
        {
            _onSetOn = onValueChange;
            var toggles = m_Toggles.CopyList();
            for (int i = 0; i < toggles.Count; i++)
            {
                if (i < keys.Count)
                {
                    toggles[i].gameObject.SetActive(true);
                    var toggle = toggles[i] as IGroupableToggleButton;
                    toggle.SetKey(keys[i]);
                    toggle.SetLocale(locales[i]);
                    toggle.onValueChanged.RemoveAllListeners();
                    toggle.onValueChanged.AddListener((value) => OnValueChanged(toggle, value));
                }
                else
                {
                    toggles[i].gameObject.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Взвести HorizonToggle с указанным ключем в true
        /// </summary>
        /// <param name="key"></param>
        public void SetOn(string key)
        {
            foreach (IGroupableToggleButton item in m_Toggles)
            {
                if (item.key == key && item.gameObject.activeInHierarchy)
                {
                    item.isOn = true;
                }
            }
        }
        /// <summary>
        /// Колбек. Вызывается когда один из HorizonToggle взводится меняет значение
        /// </summary>
        /// <param name="toggle"></param>
        /// <param name="value"></param>
        private void OnValueChanged(IGroupableToggleButton toggle, bool value)
        {
            if (value)
            {
                _onSetOn(toggle.key);
            }
        }
    }
}
