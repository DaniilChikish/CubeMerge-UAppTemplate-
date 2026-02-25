using System;
using System.Collections.Generic;
using UApp.Client.Configs;
using UApp.Client.Signals;
using UApp.Core.DataModels.Private.Schemes;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UniRx;
using Utility.Extensions.Json;

namespace UApp.Client.DataModels.Private.Schemes
{
    public class AccountModelScheme : BasePrivateModelScheme, IAccountModelScheme
    {
        public string _appVersion;
        public string _os;

        public string _inviteLink;

        public string _playerName;

        public string _messagingToken;

        public string _facebookId;
        public string _googleId;
        public string _appleId;
        public string _gameCenterId;

        public bool _facebookLogged;
        public bool _googleLogged;
        public bool _appleLogged;
        public bool _gameCenterLogged;

        public long _lastVisit = DateTimeOffset.Now.ToUnixTimeSeconds();
        public long _createTime = DateTimeOffset.Now.ToUnixTimeSeconds();

        public bool _cheater;
        public int _cheaterType;

        public bool _payingUser;

        public bool _personalizedAds;
        private GameConfig gameConfig;
        private ITimeManager timeManager;
        private Action<string, bool> _onSetKeyDirty;


        #region Base Account
        public string PlayerName
        {
            get => _playerName;
            set
            {
                _playerName = value;
                SetKeyDirty("PlayerName", true);

                if (value != gameConfig.DefaultPlayerName)
                    MessageBroker.Default.Publish(new GameEventSignal("name_changed"));
            }
        }

        public string AppVersion
        {
            get => _appVersion;
            set
            {
                _appVersion = value;
                SetKeyDirty("AppVersion");
            }
        }

        public string InviteLink
        {
            get => _inviteLink;
            set
            {
                _inviteLink = value;
                SetKeyDirty("InviteLink");
            }
        }
        public string MessagingToken
        {
            get => _messagingToken;
            set
            {
                _messagingToken = value;
                SetKeyDirty("MessagingToken");
            }
        }
        public long LastVisit
        {
            get => _lastVisit;
            set
            {
                _lastVisit = value;
                SetKeyDirty("LastVisit");
            }
        }

        public long CreateTime
        {
            get => _createTime;
            set
            {
                _createTime = value;
                SetKeyDirty("CreateTime");
            }
        }

        public bool Cheater
        {
            get => _cheater;
            set
            {
                _cheater = value;
                SetKeyDirty("Cheater");
            }
        }

        public int CheaterType
        {
            get => _cheaterType;
            set
            {
                _cheaterType = value;
                SetKeyDirty("CheaterType");
            }
        }
        public bool PersonalizedAds
        {
            get => _personalizedAds;
            set
            {
                //IronSource.Agent.setConsent(value);
                _personalizedAds = value;
                SetKeyDirty("PersonalizedAds");
            }
        }
        #endregion

        #region Social Account
        public bool FacebookLogged
        {
            get => _facebookLogged;
            protected set
            {
                _facebookLogged = value;
                SetKeyDirty("FacebookLogged");

                if (value == false)
                {
                    FacebookId = default;
                }
            }
        }

        public bool GoogleLogged
        {
            get => _googleLogged;
            protected set
            {
                _googleLogged = value;
                SetKeyDirty("GoogleLogged");
            }
        }

        public bool AppleLogged
        {
            get => _appleLogged;
            protected set
            {
                _appleLogged = value;
                SetKeyDirty("AppleLogged");
            }
        }

        public bool GameCenterLogged
        {
            get => _gameCenterLogged;
            protected set
            {
                _gameCenterLogged = value;
                SetKeyDirty("GameCenterLogged");
            }
        }

        public bool PayingUser => _payingUser;

        public string FacebookId
        {
            get => _facebookId;
            protected set
            {
                _facebookId = value;
                SetKeyDirty("FacebookId");
                if (value != default)
                    MessageBroker.Default.Publish(new SocialConnectedSignal("FacebookId", value));
            }
        }

        public string GoogleId
        {
            get => _googleId;
            set
            {
                _googleId = value;
                SetKeyDirty("GoogleId");
                if (value != default)
                    MessageBroker.Default.Publish(new SocialConnectedSignal("GoogleId", value));
            }
        }

        public string AppleId
        {
            get => _appleId;
            set
            {
                _appleId = value;
                SetKeyDirty("AppleId");
                if (value != default)
                    MessageBroker.Default.Publish(new SocialConnectedSignal("AppleId", value));
            }
        }

        public string GameCenterId
        {
            get => _gameCenterId;
            set
            {
                _gameCenterId = value;
                SetKeyDirty("GameCenterId");
            }
        }

        public void SetFacebookLoggedIn(string id)
        {
            FacebookLogged = true;
            FacebookId = id;
            //MessageBroker.Default.Publish(new AnalyticsCustomEventSignal("signed_in_with_socials").Add("social", "Facebook"));
        }
        public void SetFacebookLoggedOut()
        {
            FacebookLogged = false;
        }
        public void SetGoogleLoggedIn(string id)
        {
            GoogleLogged = true;
            GoogleId = id;
            //MessageBroker.Default.Publish(new AnalyticsCustomEventSignal("signed_in_with_socials").Add("social", "Google"));
        }
        public void SetGoogleLoggedOut()
        {
            GoogleLogged = false;
            GoogleId = default;
        }
        public void SetAppleLoggedIn(string id)
        {
            AppleLogged = true;
            AppleId = id;
            //MessageBroker.Default.Publish(new AnalyticsCustomEventSignal("signed_in_with_socials").Add("social", "Apple"));
        }
        public void SetAppleLoggedOut()
        {
            AppleLogged = false;
            AppleId = default;
        }
        public void SetGameCenterLoggedIn(string id)
        {
            GameCenterLogged = true;
            GameCenterId = id;
            //MessageBroker.Default.Publish(new AnalyticsCustomEventSignal("signed_in_with_socials").Add("social", "GameCenter"));
        }
        public void SetGameCenterLoggedOut()
        {
            GameCenterLogged = false;
            GameCenterId = default;
        }
        #endregion

        protected override Dictionary<string, object> SerializeProperties()
        {
            return new Dictionary<string, object>
            {
                ["InviteLink"] = _inviteLink,
                ["AppVersion"] = _appVersion,
                ["OS"] = _os,
                ["PlayerName"] = _playerName,
                ["MessagingToken"] = _messagingToken,
                ["FacebookId"] = _facebookId,
                ["GoogleId"] = _googleId,
                ["AppleId"] = _appleId,
                ["GameCenterId"] = _gameCenterId,
                ["FacebookLogged"] = _facebookLogged,
                ["GoogleLogged"] = _googleLogged,
                ["AppleLogged"] = _appleLogged,
                ["GameCenterLogged"] = _gameCenterLogged,
                ["LastVisit"] = _lastVisit,
                ["CreateTime"] = _createTime,
                ["Cheater"] = _cheater,
                ["CheaterType"] = _cheaterType,
                ["PersonalizedAds"] = _personalizedAds
            };
        }

        protected override void DeserializeProperties(Dictionary<string, object> data)
        {
            _appVersion = data.GetJsonValue<string>("AppVersion");
            _os = data.GetJsonValue<string>("OS");

            _inviteLink = data.GetJsonValue<string>("InviteLink");

            _playerName = data.GetJsonValue<string>("PlayerName");

            _messagingToken = data.GetJsonValue<string>("MessagingToken");

            _facebookId = data.GetJsonValue<string>("FacebookId");
            _googleId = data.GetJsonValue<string>("GoogleId");
            _appleId = data.GetJsonValue<string>("AppleId");
            _gameCenterId = data.GetJsonValue<string>("GameCenterId");

            _facebookLogged = data.GetJsonValue<bool>("FacebookLogged");
            _googleLogged = data.GetJsonValue<bool>("GoogleLogged");
            _appleLogged = data.GetJsonValue<bool>("AppleLogged");
            _gameCenterLogged = data.GetJsonValue<bool>("GameCenterLogged");


            _lastVisit = data.GetJsonValue<int>("LastVisit");
            _createTime = data.GetJsonValue<int>("CreateTime");
            _cheater = data.GetJsonValue<bool>("Cheater");
            _cheaterType = data.GetJsonValue<int>("CheaterType");

            _personalizedAds = GetValue<bool>("PersonalizedAds", data);

            _payingUser = GetValue<bool>("PayingUser", data);
        }

        internal void Initialize(GameConfig gameConfig, ITimeManager timeManager, Action<string, bool> onSetKeyDirty)
        {
            this.gameConfig = gameConfig;
            this.timeManager = timeManager;
            _onSetKeyDirty = onSetKeyDirty;
        }
        protected void SetKeyDirty(string key, bool notify = true)
        {
            AddDirtyKey(key);
            _onSetKeyDirty(key, notify);
        }

        internal void Setup()
        {
            FacebookLogged = false;
            GoogleLogged = false;
            AppleLogged = false;
            GameCenterLogged = false;
            LastVisit = timeManager.CurrentTime;
            CreateTime = timeManager.CurrentTime;
            PlayerName = gameConfig.DefaultPlayerName;
            PersonalizedAds = true;
        }
    }
}
