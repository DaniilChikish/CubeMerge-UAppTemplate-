namespace UApp.Core.Main.Interfaces
{
    /// <summary>
    /// Интерфейс для получение состояния
    /// </summary>
    public interface IGetState<T>
    {
        /// <summary>
        /// Получить состояние
        /// </summary>
        T GetState();
    }
}