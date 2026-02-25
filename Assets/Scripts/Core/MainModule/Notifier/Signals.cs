using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;

namespace UApp.Core.Main.Signals
{
    public class EverySecondSignal
    {
    }

    public class OnApplicationPauseSignal
    {
        public readonly bool IsPause;
        public OnApplicationPauseSignal(bool isPause)
        {
            IsPause = isPause;
        }
    }

    public class OnApplicationFocusSignal
    {
        public readonly bool IsFocus;
        public OnApplicationFocusSignal(bool isFocus)
        {
            IsFocus = isFocus;
        }
    }

    public class OnApplicationQuitSignal
    {
        public OnApplicationQuitSignal() { }
    }

    public class BootRegistrationSignal
    {
        public IAsyncBootable TypeRef;
        public List<Type> Dependencies;
    }

    public class LoadingScreenSetActiveSignal
    {
        public readonly bool Enabled;
        public bool Instantly;
        public LoadingScreenSetActiveSignal(bool state)
        {
            Enabled = state;
        }
    }

    /// <summary>
    /// Когда окно загрузки фактически закрылось
    /// </summary>
    public class OnLoadingScreenClosedSignal
    {

    }

    /// <summary>
    /// Сообщить всем, что все классы были проинициализированы
    /// Можно стартонуть логику игры
    /// </summary>
    public class GameStartedSignal
    {

    }
    public class ConnectSignal
    {

    }
    public class SceneLoaded
    {
        private string _nameScene;

        public string NameScene => _nameScene;

        public SceneLoaded(string nameScene)
        {
            _nameScene = nameScene;
        }
    }
    public class GetLoadingStatusCallBackSignal
    {
        public readonly Action<float> Callback;
        public GetLoadingStatusCallBackSignal(Action<float> callback)
        {
            Callback = callback;
        }
    }
    public class OnMidnightSignal
    {
    }
    public class OnLocalMidnightSignal
    {
    }

    public class OnMinutePassedSignal
    {
    }
    /// <summary>
    /// Сигнал для обновления серверного времени в TimeManager
    /// </summary>
    public class UpdateServerTimeSignal
    {
        public int Time;
    }
    public class OnServerTimeUpdatedSignal
    {

    }
    public class AddressableLoadingStartSignal
    {
    }

    public class AddressableLoadingFinishSignal
    {
    }


    /// <summary>
    /// Сигнал для срабатывания триггера. По этому сигналу триггер должен считать события для своих условий.
    /// Название события, формат entityname_eventname, например: field_plant, building_сraft и т.д.
    /// </summary>
    public class GameEventSignal
    {
        public string Eventname;

        private GameeventParamsContainer _params;

        public GameEventSignal(string eventname) : this(eventname, new GameeventParamsContainer())
        {
        }
        public GameEventSignal(string eventname, GameeventParamsContainer @params)
        {
            Eventname = eventname;
            _params = @params;
        }

        /// <summary>
        /// Добавление параметров с задаными значениями.
        /// </summary>
        /// <param name="param"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public GameEventSignal Add(EventParams param, int value)
        {
            _params.Add(param, value);
            return this;
        }
        public GameEventSignal Add(EventParams param, float value)
        {
            _params.Add(param, value);
            return this;
        }
        public GameEventSignal Add(EventParams param, string value)
        {
            _params.Add(param, value);
            return this;
        }
        public GameEventSignal Add(EventParams param, object value)
        {
            _params.Add(param, value);
            return this;
        }
        public GameEventSignal AddParams(List<KeyValuePair<EventParams, object>> signalParams)
        {
            _params.AddParams(signalParams);
            return this;
        }
        public T GetParam<T>(EventParams param) => _params.GetParam<T>(param);
        public object GetFirstParam() => _params.GetFirstParam();
        public Dictionary<EventParams, object> GetAll() => _params;
        public Dictionary<string, object> GetAllToString() => _params.GetAllToString();
        public GameeventParamsContainer GetParamsContainer() => _params;

        public override string ToString()
        {
            return $"Eventname: {Eventname};\n\rParams:\n\r{_params.ToString()}";
        }
    }

    ///// <summary>
    ///// Сигнал на изменение состояния игры
    ///// </summary>
    //public class ChangeGameStateSignal
    //{
    //    public readonly GameState GameState;

    //    public ChangeGameStateSignal(GameState gameState)
    //    {
    //        GameState = gameState;
    //    }
    //}
    ///// <summary>
    ///// Сигнал на изменение состояния игры
    ///// </summary>
    //public class GameStateChangedSignal
    //{
    //    public readonly GameState GameState;

    //    public GameStateChangedSignal(GameState gameState)
    //    {
    //        GameState = gameState;
    //    }
    //}
}