namespace UApp.Core.Main.Interfaces
{
    public interface IObservableManager
    {
        /// <summary>
        /// Получить значение на сколько прцентов загрузился класс на данный момент. Возвращает число [0 - 1]
        /// </summary>
        /// <returns></returns>
        float GetLoadingProgress();
    }
}
