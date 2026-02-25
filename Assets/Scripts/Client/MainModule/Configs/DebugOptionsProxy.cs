using UApp.Client.Managers;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UnityEngine;
using Zenject;

namespace UApp.Client.Configs
{
    public class DebugOptionsProxy : Singleton<DebugOptionsProxy>, IInitializable, IDebugOptions
    {
        private DiContainer _diContainer;
        private GameManager _gameManager;
        private IWrappedLogger _logger;

        public DebugOptionsProxy(DiContainer diContainer, GameManager gameManager, IWrappedLogger logger)
        { 
            Instance = this;
            _diContainer = diContainer;
            _gameManager = gameManager;
            _logger = logger;
        }
        public void Initialize()
        {
        }
        public DiContainer DiContainer => _diContainer;
        public LogLevel LogLevel
        {
            get => _logger.Level; 
            set => _logger.Level = value;
        }
        public bool ShowIds { get; set; } = Application.isEditor;
        public bool ShowLocaleKey { get; set; } = false;
        public bool ExtendedLogHTTP { get; set; } = false;
        public bool ExtendedLogEvents { get; set; } = false;
        public bool ExtendedLogAnalytics { get; set; } = false;

        public bool bypassRewardedAD = false;

        public bool BypassRewardedAD { get { return Application.isEditor || bypassRewardedAD; } }

        public bool OverrideServerTime
        {
            get
            {
#if UNITY_EDITOR
                return _gameManager.OverrideServerTime;
#else
                return false;
#endif
            }
        }

        public int OverridedLocalTimezone
        {
            get
            {
#if UNITY_EDITOR
                return _gameManager.OverridedLocalTimezone;
#else
                return 0;
#endif
            }
        }

        public double OverridedServerTime
        {
            get
            {
#if UNITY_EDITOR
                return _gameManager.OverridedServerTime;
#else
                return 0;
#endif
            }
        }

        public bool PullDataOnInit => _gameManager.PullDataOnInit;
        public bool PullDataOnSignal => _gameManager.PullDataOnSignal;
        public bool PreventPushData => _gameManager.PreventPushData;
        public bool OverrideUser => _gameManager.PreventPushData && _gameManager.OverrideUser;

        public int OverridedUserId => _gameManager.OverridedUserId;
        public string OverridedUserPassword => _gameManager.OverridedUserPassword;
    }
}
