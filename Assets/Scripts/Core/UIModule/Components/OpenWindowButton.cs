using UApp.Core.UI.Signals;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Client.UI.Components
{
    [RequireComponent(typeof(Button))]
    internal class OpenWindowButton : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private string _windowName;

        [Inject]
        private void Inject()
        {
        }
        private void OnValidate()
        {
            _button = GetComponent<Button>();
        }
        private void OnEnable()
        {
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            MessageBroker.Default.Publish(new OpenWindowSignal(_windowName));
        }
    }
}
