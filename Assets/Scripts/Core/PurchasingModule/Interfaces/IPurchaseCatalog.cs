using System.Collections.Generic;

namespace UApp.Core.Purchasing.Interfaces
{
    /// <summary>
    /// Интерфес каталога покупок. Каталог формируется в конкретной реализации игры и используется 
    /// в менеджере покупок для получения информации о покупаемом товаре
    /// </summary>
    public interface IPurchaseCatalog
    {
        /// <summary>
        /// Каталог продуктов
        /// </summary>
        IEnumerable<IPurchaseProduct> Products { get; }
        /// <summary>
        /// Инициализация каталога. В этом методе необходимо заполнить каталог List<IPurchaseproduct> Products 
        /// </summary>
        void Initialize();
        /// <summary>
        /// Получение элемента каталога
        /// </summary>
        IPurchaseProduct this[string productId] { get; }
    }
}