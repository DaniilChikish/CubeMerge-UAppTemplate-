namespace UApp.Core.Main.Interfaces
{
    /// <summary>
    /// Булевый IStateable<bool>
    /// </summary>
    public interface IToggleable : IStateable<bool>
    {
        /// <summary>
        /// Обернуть текущее состояние на противоположное
        /// </summary>
        void RevertState();
    }

    /// <summary>
    /// Репозиторий для множеств IStateable<bool>, а так же интерфейса IToggleable
    /// </summary>
    public interface IToggleableRepositoryController : ISetStateRepositoryController<bool>, IToggleable
    {

    }
}