using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using NaughtyAttributes;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Core.Main
{
    public abstract class BaseGameManager : MonoBehaviour, IGameManager
    {
        [InfoBox("Основний гейм менеджер. Стежить за подіями Unity та надсилає сигнали про них через MessageBroker", EInfoBoxType.Normal)]
        [SerializeField] private bool _lockFPS = true;
        [SerializeField, ReadOnly] private string platform;
        [SerializeField, ReadOnly] private string version;

        [Inject] private IMainConfig _mainConfig;

        public MonoBehaviour CorutoneRunner => this;

        protected virtual void Awake()
        {
        }

        protected virtual void Start()
        {
            DontDestroyOnLoad(this.gameObject);
            platform = Application.platform.ToString();
            version = Application.version.ToString();

            if (_lockFPS)
                Application.targetFrameRate = _mainConfig.TargetFrameRate;
        }

        private void OnApplicationPause(bool pause)
        {
            MessageBroker.Default.Publish(new OnApplicationPauseSignal(pause));
        }

        private void OnApplicationFocus(bool focus)
        {
            MessageBroker.Default.Publish(new OnApplicationFocusSignal(focus));
        }

        private void OnApplicationQuit()
        {
            MessageBroker.Default.Publish(new OnApplicationQuitSignal());
        }
    }
}