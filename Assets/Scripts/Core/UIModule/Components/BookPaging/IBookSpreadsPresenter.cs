namespace UApp.Core.UI.Components.BookPaging
{
    /// <summary>
    /// Интерфейс для презентера книги, который визуализирует контент на левой и правой страницах разворота
    /// </summary>
    public interface IBookSpreadsPresenter
    {
        /// <summary>
        /// Отображает разворот книги с соотв. содержимым на левой и правой страницах
        /// </summary>
        /// <param name="bookSpread">экземпляр объекта разворота книги, хрант индексы левой и правой страниц</param>
        void DisplayBookSpread(BookSpreadsRotator.BookSpread bookSpread);
    }
}