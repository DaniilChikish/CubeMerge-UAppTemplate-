using System;
using System.Collections.Generic;
using UApp.Client.Configs;
using UApp.Client.Signals;
using UApp.Core.DataModels.Private.Schemes;
using UniRx;
using Utility.Extensions.Json;

namespace UApp.Client.DataModels.Private.Schemes
{
    public class PlayerCustomisationModelScheme : BasePrivateModelScheme, IPlayerCustomisationModelScheme
    {
        private string _avatar;
        private bool _avatarShow;
        protected GameConfig gameConfig;
        private Action<string, bool> _onSetKeyDirty;

        #region Player Customisation
        public virtual string Avatar
        {
            get => _avatar;
            set
            {
                _avatar = value;
                MessageBroker.Default.Publish(new AvatarPlayerChanged(_avatar));
                SetKeyDirty("Avatar", true);
            }
        }

        public virtual bool AvatarShow
        {
            get => _avatarShow;
            set
            {
                _avatarShow = value;
                SetKeyDirty("AvatarShow", true);
            }
        }
        #endregion

        protected override Dictionary<string, object> SerializeProperties()
        {
            return new Dictionary<string, object>
            {
                ["Avatar"] = _avatar,
                ["AvatarShow"] = _avatarShow
            };
        }

        protected override void DeserializeProperties(Dictionary<string, object> data)
        {
            _avatar = data.GetJsonValue<string>("Avatar");
            _avatarShow = data.GetJsonValue<bool>("AvatarShow");
        }
        protected void SetKeyDirty(string key, bool notify = true)
        {
            AddDirtyKey(key);
            _onSetKeyDirty(key, notify);
        }
        internal void Initialize(GameConfig gameConfig, Action<string, bool> onSetKeyDirty)
        {
            this.gameConfig = gameConfig;
            _onSetKeyDirty = onSetKeyDirty;
        }

        internal void Setup()
        {
            Avatar = gameConfig.DefaultAvatar;
            AvatarShow = false;
        }
    }
}