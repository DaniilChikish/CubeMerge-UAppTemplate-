using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using UApp.Client.Configs;
using UApp.Client.DataModels.Private.Schemes;
using UApp.Core.DataModels.Private;
using UApp.Core.Locits;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Client.DataModels.Private
{
    public class PlayerModel : BaseRuntimeModel<PlayerModelScheme>, IPlayerModel
    {
        [Inject] private ITimeManager _timeManager;
        [Inject] private ILockitsManager _lockitsManager;
        [Inject] private IAuthenticationManager _authentication;
        public override string DataName => "player";

        public IAccountModelScheme Account => Data.Account;

        public IPlayerProgressModelScheme Progress => Data.Progress;

        public IPlayerCustomisationModelScheme Customisation => Data.Customisation;

        #region UserSettings
        public string CurrentLanguage
        {
            get => _lockitsManager.CurrentLanguage;
        }

        private readonly string PREFS_KEY_SOUND = "SoundLevel";

        public float SoundLevel
        {
            get
            {
                return PlayerPrefs.GetFloat(PREFS_KEY_SOUND, 1);
            }
            set
            {
                PlayerPrefs.SetFloat(PREFS_KEY_SOUND, value);
            }
        }
        private readonly string PREFS_KEY_MUSIC = "MusicLevel";

        public float MusicLevel
        {
            get
            {
                return PlayerPrefs.GetFloat(PREFS_KEY_MUSIC, 1);
            }
            set
            {
                PlayerPrefs.SetFloat(PREFS_KEY_MUSIC, value);
            }
        }
        #endregion

        public override async UniTask Merge(Dictionary<string, object> inData)
        {
            Debug.Log(JsonConvert.SerializeObject(inData));
            await base.Merge(inData);
            if (Data.Account.Cheater)
            {
                //signalBus.Fire(new OpenWindowSignal(AccountBlockedWindowController.PrefabName));
            }
        }

        public override void Setup()
        {
            base.Setup();
            Data.Initialize((GameConfig)MainConfig, _timeManager, OnSetKeyDirty);
            Data.Setup();
            SoundLevel = 1;
            MusicLevel = 1;
        }

        public override void Initialize()
        {
            base.Initialize();
            Data.Initialize((GameConfig)MainConfig, _timeManager, OnSetKeyDirty);
            //MessageBroker.Default.Receive<ReceiveFirebaseAppTokenSignal>().Subscribe(ReceiveFirebaseAppToken);
            MessageBroker.Default.Receive<OnMinutePassedSignal>().Subscribe(OnMinutePassedSignal);
            UpdateLastVisit();
            CheckOS();

            //cигнал ReceiveFirebaseAppToken виконується до ініціалізації приватних моделей
            //так що ми записуємо токен в PlayerPrefs і переносимо в документ
            var prefsToken = PlayerPrefs.GetString("fcm_token");
            if (!string.IsNullOrEmpty(prefsToken) && prefsToken != Data.Account.MessagingToken)
                Data.Account.MessagingToken = prefsToken;
        }

        private void CheckOS()
        {
            var os = UnityEngine.Application.platform.ToString();
#if UNITY_IOS
            os = "iOS";
#elif UNITY_ANDROID
            os = "Android";
#elif STORE_AMAZON
            os = "Amazon";
#endif
            if (Data.Account._os == os)
                return;
            Data.Account._os = os;
            Data.AddDirtyKey("OS");
        }
        private void OnMinutePassedSignal(OnMinutePassedSignal signal)
        {
            UpdateLastVisit();
        }
        private void UpdateLastVisit()
        {
           Data.Account.LastVisit = _timeManager.CurrentTime;
        }

        //private void ReceiveFirebaseAppToken(ReceiveFirebaseAppTokenSignal obj)
        //{
        //   Data.Account.MessagingToken = obj.Token;
        //}
    }
}