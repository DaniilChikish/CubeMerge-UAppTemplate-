using System;
using System.Collections.Generic;
using UApp.Client.Configs;
using UApp.Core.DataModels.Private.Schemes;
using UApp.Core.Main.Interfaces;
using Utility;

namespace UApp.Client.DataModels.Private.Schemes
{
    public class PlayerModelScheme : IPrivateModelScheme
    {
        private AccountModelScheme _account;
        public AccountModelScheme Account { get { return _account; } }

        private PlayerProgressModelScheme _progress;
        public PlayerProgressModelScheme Progress { get { return _progress; } }

        private PlayerCustomisationModelScheme _customisation;
        public PlayerCustomisationModelScheme Customisation { get { return _customisation; } }

        public Dictionary<string, object> Serialize()
        {
            return Account.Serialize()
                .AddRange(Progress.Serialize())
                .AddRange(Customisation.Serialize());
        }
        public void Deserialize (Dictionary<string, object> data)
        {
            _account.Deserialize(data);
            _progress.Deserialize(data);
            _customisation.Deserialize(data);
        }

        public Dictionary<string, object> GetDirtyData()
        {
            return Account.GetDirtyData().AddRange(Progress.GetDirtyData()).AddRange(Customisation.GetDirtyData());
        }

        internal void Initialize(GameConfig gameConfig, ITimeManager timeManager, Action<string, bool> onSetKeyDirty)
        {
            _account = new AccountModelScheme();
            _account.Initialize(gameConfig, timeManager, onSetKeyDirty);
            _progress = new PlayerProgressModelScheme();
            _progress.Initialize(onSetKeyDirty);
            _customisation = new PlayerCustomisationModelScheme();
            _customisation.Initialize(gameConfig, onSetKeyDirty);
        }

        internal void Setup()
        {
            _account.Setup();
            _progress.Setup();
            _customisation.Setup();
        }

        public void AddDirtyKey(string key)
        {
            _account.AddDirtyKey(key);
            _progress.AddDirtyKey(key);
            _customisation.AddDirtyKey(key);
        }

        public void RemoveDirty(List<string> keys)
        {
            _account.RemoveDirty(keys);
            _progress.RemoveDirty(keys);
            _customisation.RemoveDirty(keys);
        }
    }
}
