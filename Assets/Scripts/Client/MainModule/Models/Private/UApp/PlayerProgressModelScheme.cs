using CodeStage.AntiCheat.ObscuredTypes;
using System;
using System.Collections.Generic;
using UApp.Client.Controllers.Triggers.Signals;
using UApp.Client.Signals;
using UApp.Core.DataModels.Private.Schemes;
using UApp.Core.Main.Signals;
using UniRx;
using Utility.Extensions.Json;

namespace UApp.Client.DataModels.Private.Schemes
{
    public class PlayerProgressModelScheme : BasePrivateModelScheme, IPlayerProgressModelScheme
    {
        private ObscuredInt _level = 1;
        private ObscuredInt _tutorStep = 0;
        private bool _tutorIsActive = false;
        private ObscuredInt _rating = 0;
        private ObscuredInt _league;
        private int _fraction;
        private Action<string, bool> _onSetKeyDirty;
        private int _powerLevel;
        internal void Initialize(Action<string, bool> onSetKeyDirty)
        {
            _onSetKeyDirty = onSetKeyDirty;
            MessageBroker.Default.Receive<InvokeTriggerSignal>().Subscribe(OnTriggerSignal);
        }

        private void OnTriggerSignal(InvokeTriggerSignal signal)
        {
            foreach (var entity in signal.Entities)
            {
                if (entity.collection == "flag")
                {
                    if (bool.TryParse(entity.newState, out bool state))
                    {
                        SetFlag(entity.item, state);
                    }
                }
                if (entity.collection == "globalValue")
                {
                    SetOrUpdateGlobalVariable(entity.item, entity.newState);
                }
            }
        }

        protected override Dictionary<string, object> SerializeProperties()
        {
            return new Dictionary<string, object>
            {
                ["Level"] = _level.ToString(),
                ["TutorialStep"] = _tutorStep.ToString(),
                ["TutorialIsActive"] = _tutorIsActive.ToString(),
                ["Flags"] = _flags,
                ["GlobalVariables"] = _globalVariables,
                ["PowerLevel"] = _powerLevel
            };
        }
        protected override void DeserializeProperties(Dictionary<string, object> data)
        {
            _level = data.GetJsonValue<int>("Level");
            _tutorStep = data.GetJsonValue<int>("TutorialStep");
            _tutorIsActive = data.GetJsonValue<bool>("TutorialIsActive");
            _rating = data.GetJsonValue<int>("Rating");
            _league = data.GetJsonValue<int>("League");
            _fraction = data.GetJsonValue<int>("Fraction");
            _powerLevel = data.GetJsonValue<int>("PowerLevel");
            if (data.ContainsKey("Flags"))
            {
                _flags = data.GetJsonValue<List<string>>("Flags");
            }
            if (_flags == null)
            {
                _flags = new List<string>();
            }
            if (data.ContainsKey("GlobalVariables"))
            {
                _globalVariables = data.GetJsonValue<Dictionary<string, string>>("GlobalVariables");
            }
            if (_globalVariables == null)
            {
                _globalVariables = new Dictionary<string, string>();
            }
        }
        protected void SetKeyDirty(string key, bool notify = true)
        {
            AddDirtyKey(key);
            _onSetKeyDirty(key, notify);
        }

        internal void Setup()
        {
            Level = 1;
            TutorialStep = 1;
        }

        #region Player Progress
        /// <summary>
        /// Уровень игрока
        /// Значение по умолчанию - 0; Значение устанавлаваемое при создании модели - 1 (получение 0 как значение уровня говорит об ошибке).
        /// Значение используется напрямую при проверках и при выводе.
        /// </summary>
        public int Level
        {
            get => _level;
            set
            {
                _level = value;
                SetKeyDirty("Level", true);
            }
        }
        public int TutorialStep
        {
            get => _tutorStep;
            set
            {
                _tutorStep = value;
                SetKeyDirty("TutorialStep", true);
            }
        }
        public bool TutorialIsActive
        {
            get => _tutorIsActive;
            set
            {
                _tutorIsActive = value;
                SetKeyDirty("TutorialIsActive", true);
            }
        }
        public int Rating
        {
            get => _rating;
            set => _rating = value;
        }

        public bool IsAvailableLevel(int requestLvl) => Level >= requestLvl;

        private List<string> _flags = new List<string>();

        public void SetFlag(string flag, bool value)
        {
            if (!_flags.Contains(flag) && value)
            {
                _flags.Add(flag);
                SetKeyDirty("Flags", true);
            }
            if (_flags.Contains(flag) && !value)
            {
                _flags.Remove(flag);
                SetKeyDirty("Flags", true);
            }
            MessageBroker.Default.Publish(new GameEventSignal(GameEventName.PlayerFlagSet).Add(EventParams.ID, flag).Add(EventParams.State, value));
        }
        public bool GetFlag(string flag)
        {
            return _flags.Contains(flag);
        }

        private Dictionary<string, string> _globalVariables = new Dictionary<string, string>();

        public void SetOrUpdateGlobalVariable(string name, string value)
        {
            if (_globalVariables.ContainsKey(name))
            {
                _globalVariables[name] = value;
            }
            else
            {
                _globalVariables.Add(name, value);
            }
            SetKeyDirty("GlobalVariables", true);
            MessageBroker.Default.Publish(new GameEventSignal(GameEventName.PlayerGlobalVariableSet).Add(EventParams.ID, name).Add(EventParams.State, value));
        }
        public string GetGlobalVariable(string name)
        {
            return _globalVariables.ContainsKey(name) ? _globalVariables[name] : null;
        }

        public void SetPowerLevel(int power)
        {
            _powerLevel = power;
            SetKeyDirty("PowerLevel", true);
        }
        #endregion
    }
}
