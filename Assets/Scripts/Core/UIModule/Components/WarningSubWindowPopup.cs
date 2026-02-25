using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Вывод информационного сообщения внутри базового окна с возможностью закрыть окно тапом на нем или на любой области вне окна
    /// </summary>
    [RequireComponent(typeof(TextMeshProUGUI), typeof(Button))]
    public abstract class BaseWarningSubWindowPopup : BaseSubwindow
    {
        [SerializeField] private BindLocale _bindLocale;

        protected override void Awake()
        {
            base.Awake();
            
            var blockPanel = GetComponent<Button>();
            blockPanel.onClick.AddListener(() => SetActive(false));
        }

        public void Init(string key)
        {
            _bindLocale.Localize(key);
        }
    }
}