using System;

namespace UApp.Core.Main.Interfaces
{
    /// <summary>
    /// Интерфейс работы над состояниями: назначить, узнать состояние, событие на изменение состояния
    /// </summary>
    public interface IStateable<T> : ISetState<T>, IGetState<T>
    {
        /// <summary>
        /// Событие смены состояния
        /// </summary>
        event Action<T> OnStateChange;
    }
}