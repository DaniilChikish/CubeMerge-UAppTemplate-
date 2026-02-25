using System.Collections.Generic;
using UApp.Client.DataModels.Private.Schemes;
using UApp.Core.Main.Signals;

namespace UApp.Client.DataModels.Private
{
    /// <summary>
    /// Расширенный интерфейс модели склада.
    /// Предназначен для использования классами выполняющими сложную работу со складом
    /// </summary>
    public interface IStockModelForService : IStockModel
    {
        IReadOnlyDictionary<string, int> Currency { get; }
        IReadOnlyList<StockTransactionScheme> PendingTransactions { get; }
        new int Level { get; set; }
        StockTransactionScheme CreateTransaction(List<TransactionOperation> operations, GameeventParamsContainer @params, TransactionType type, string mechanickTag);
        IEnumerable<KeyValuePair<string, int>> GetPendingTransactionsSumm();
        void RemoveEntry(string key);
        void Submit(int index);
    }
}
