using UApp.Core.Main.Interfaces;
using System.Collections.Generic;

namespace UApp.Client.DataModels.Private
{
    /// <summary>
    /// Интерфейс модели склада
    /// Определеяет основные меоды рабрты с моделью
    /// </summary>
    public interface IStockModel : IRuntimeModel
    {
        int Level { get; }
        /// <summary>
        /// Возвращает кол-во заданного материала на складе. Считает включительно с _pendingTransactions
        /// </summary>
        /// <param name="id">Идентификатор материала</param>
        int TotalCount(string id);

        /// <summary>
        /// Возвращает кол-во заданного материала на складе
        /// </summary>
        /// <param name="id">Идентификатор материала</param>
        int Count(string id);

        /// <summary>
        /// Возвращает true, если материал с идентификатором _id в кол-ве count есть на складе.
        /// Для количества 0 всегда true.
        /// </summary>
        bool HasItem(string id, int count);
        /// <summary>
        /// Возвращает true, если материал с идентификатором _id в кол-ве count есть на складе.
        /// Для количества 0 всегда true.
        /// </summary>
        bool HasItem(string id);
        /// <summary>
        /// Возвращает true, если материал с идентификатором _id есть на складе.
        /// </summary>
        bool HasItems(IEnumerable<KeyValuePair<string, int>> items);
    }
}
