using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Controllers;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Core.UI.HUD.GeneralHUDButtons
{
    /// <summary>
    /// Базовый контроллер, отвечающий за обработку нажатия на HUD кнопку
    /// Позволяет при нажатии открывать окно с опциональными параметрами
    /// В классах-наследниках в методе Awake определяем ключ окна, которое должно быть открыто
    /// </summary>
    public class BaseGeneralButtonController : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private bool _isforciblyTurnOn;
        
        private string _prefabName;
        private BaseWindowParams _params;
      
        protected void Initialize(string prefabName, BaseWindowParams @params = null)
        {
            _prefabName = prefabName;
            _params = @params;

            if (_button != null)
            {
                _button.onClick.RemoveAllListeners();
                _button.onClick.AddListener(OpenWindow);
            }
        }

        protected virtual void OpenWindow()
        {
            if(_params != null)
                MessageBroker.Default.Publish(new OpenWindowSignal(_prefabName)
                {
                    CustomParams = _params
                });
            else 
                MessageBroker.Default.Publish(new OpenWindowSignal(_prefabName));
        }

        protected virtual void OnDestroy()
        {
            if (_button != null)
            {
                _button.onClick.RemoveAllListeners();
            }
        }

        protected virtual bool IsActivatedCondition()
        {
            return true;
        }

        /// <summary>
        /// Îáíîâèòü ñòàòóñ îòîáðàæåíèå èêîíêè
        /// </summary>
        protected virtual void UpdateIconStatus()
        {
            bool isActivateState = _isforciblyTurnOn || IsActivatedCondition();
            gameObject.SetActive(isActivateState);
        }
    }
}
