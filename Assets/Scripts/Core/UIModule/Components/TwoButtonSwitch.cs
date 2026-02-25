using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Переключатель состоящий из двух кнопок. Поведение и применение похоже на поведение контроллера <see cref="Toggle"/>.
    /// По нажатию на одну из кнопок меняет свое значение true-false. Каждая кнопка означает одно из состояний.
    /// Одновременно активна только одна. <see cref="_enable"/> Для кнопки переключения false->true. <see cref="_disable"/> Для кнопки переключения true->false.
    /// Применяется когда необходимо реализовать функционал похожий на контроллер <see cref="Toggle"/>, но с визуальным поведением <see cref="Button"/>.
    /// </summary>
    public class TwoButtonSwitch : MonoBehaviour, IGroupableToggleButton
    {
        [SerializeField] private Button _enable;
        [SerializeField] private BindLocale _enableLable;
        [SerializeField] private Button _disable;
        [SerializeField] private BindLocale _disableLable;
        public UnityEvent<bool> onValueChanged { get; } = new UnityEvent<bool>();
        private bool _isOn;
        
        public bool isOn { 
            get => _isOn; 
            set {
                Set(value);
            } 
        }
        public string key { get; private set; }

        private void Start()
        {
            _enable.onClick.RemoveAllListeners();
            _enable.onClick.AddListener(OnButtonClick);
            _disable.onClick.RemoveAllListeners();
            _disable.onClick.AddListener(OnButtonClick);
        }

        private void OnButtonClick()
        {
            isOn = !isOn;
        }

        /// <summary>
        /// Включить/выключить кнопки переключаля.(Выключаются обе, включается только одна в зависимости от положения)
        /// </summary>
        /// <param name="value"></param>
        public void SetActive(bool value)
        {
            if (value)
            {
                _enable.gameObject.SetActive(!isOn);
                _disable.gameObject.SetActive(isOn);
            }
            else
            {
                _enable.gameObject.SetActive(false);
                _disable.gameObject.SetActive(false);
            }
        }
        private void OnDestroy()
        {
            _enable.onClick.RemoveAllListeners();
            _disable.onClick.RemoveAllListeners();
        }

        public void EnableConnectedButtons(bool enable)
        {
            _enable.interactable = enable;
        }

        public void SetIsOnWithoutNotify(bool value)
        {
            Set(value, false);
        }
        void Set(bool value, bool sendCallback = true)
        {
            if (_isOn == value)
                return;

            _isOn = value;
            _enable.gameObject.SetActive(!value);
            _disable.gameObject.SetActive(value);

            if (sendCallback)
            {
                onValueChanged.Invoke(_isOn);
            }
        }

        public void SetKey(string key)
        {
            this.key = key;
        }

        public void SetLocale(string localeKey)
        {
            _enableLable?.Localize(localeKey);
            _disableLable?.Localize(localeKey);
        }
    }
}
