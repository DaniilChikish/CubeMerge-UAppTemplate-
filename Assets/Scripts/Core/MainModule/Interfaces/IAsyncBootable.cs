using Cysharp.Threading.Tasks;
using Zenject;

namespace UApp.Core.Main.Interfaces
{
    /// <summary>
    /// Интрефейс для загружаемых типов через BootInvoker
    /// </summary>
    public interface IAsyncBootable : IInitializable, IObservableManager
    {
        /// <summary>
        /// Метод ассинхронной инициализации. Вызывается из класса <see cref="BootInvoker"/>.
        /// </summary>
        /// <returns></returns>
        UniTask InitializeAsync();

        /// <summary>
        /// Примерная относительная длительность загрузки класса. 
        /// Применяется для вычисления общей длительности загрузки и заполнения полосы отображения прогресса загрузки.
        /// </summary>
        float LoadingWeight { get; }

        /// <summary>
        /// Отмечает реализацию как закончившую инициализацию
        /// </summary>
        void MakeInitialised();

        /// <summary>
        /// Возвращает, закончил ли класс инициализацию.
        /// </summary>
        /// <returns></returns>
        public bool IsInitialized();
    }
}