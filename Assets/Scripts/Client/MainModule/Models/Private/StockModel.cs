using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using UApp.Client.DataModels.Private;
using UApp.Client.Signals;
using UApp.Core.DataModels.Private;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UApp.Client.DataModels.Private.Schemes;
using UniRx;
using Utility;
using Zenject;

namespace UApp.Client.DataModels.Private
{
    /// <summary>
    /// Модель склада игрока. Хранит информацию по кол-ву материалов на складе. 
    /// Модель реализует логику обычного и временного склада: 
    /// на склад можно положить материалы не сразу (см. <see cref="AddPendingItem"/>), например, в случае, 
    /// когда нужно выбросить материалы на карту и дождаться, пока они долетят до цели. Когда материал 
    /// долетает до цели, его надо зачислить на склад (см. <see cref="SubmitPendingItem"/>)
    /// </summary>
    public class StockModel : BaseRuntimeModel<StockScheme>, IStockModel, IStockModelForService
    {
        public override string DataName => "stock";

        [Inject] private ITimeManager _timeManager;

        /// <summary>
        /// Уровень прокачки склада.
        /// </summary>
        public int Level
        {
            get => Data.Level;
            set
            {
                Data.Level = value;
                SetKeyDirty("Level");
            }
        }

        public StockModel() : base() { }
        public StockModel(bool readOnly) : base(readOnly) { }
        public StockModel(bool readOnly, ITimeManager timeManager) : base(readOnly) 
        {
            _timeManager = timeManager;
        }

        /// <summary>
        /// Расширенный метод чтения данных с девайса. Если в предыдущую сессию _pendingTransactions 
        /// не успели зачислиться в Currency, то на старте насильно их зачисляем в Currency.
        /// </summary>
        public override void Initialize()
        {
            base.Initialize();
                _pendingTransactions = new List<StockTransactionScheme>();
        }

        public override void Setup()
        {
            Initialize();

        }

        public override async UniTask Merge(Dictionary<string, object> inData)
        {
            if (Data == null)
            {
                LogError($"Merge not inited document! {GetType()}");
            }
            else
            {

                //предполагаем что нам приходят только измененные поля и заменяем их у нас
                Data.Deserialize(inData);
            }
        }

        /// <summary>
        /// Заменить все данные модели
        /// </summary>
        /// <param name="inData">новые данные</param>
        public void Replace(Dictionary<string, object> inData)
        {
            Data = new StockScheme();

            //предполагаем что нам приходят только измененные поля и заменяем их у нас
            Data.Deserialize(inData);
        }

        /// <summary>
        /// Возвращает кол-во заданного материала на складе. Считает включительно с _pendingTransactions
        /// </summary>
        /// <param name="id">Идентификатор материала</param>
        public int TotalCount(string id)
        {
            return Count(id) + PendingCount(id);
        }

        /// <summary>
        /// Возвращает кол-во заданного материала на складе
        /// </summary>
        /// <param name="id">Идентификатор материала</param>
        public int Count(string id)
        {
            if (Data.Currency.ContainsKey(id))
            {
                return Data.Currency[id];
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// Возвращает true, если материал с идентификатором _id в кол-ве count есть на складе.
        /// Для количества 0 всегда true.
        /// </summary>
        public bool HasItem(string id, int count)
        {
            return count == 0 || Data.Currency.ContainsKey(id) && Count(id) >= count;
        }
        public bool HasItem(string id)
        {
            return HasItem(id, 1);
        }

        /// <summary>
        /// Возвращает true, если список материалов есть на складе.
        /// </summary>
        public bool HasItems(IEnumerable<KeyValuePair<string, int>> items)
        {
            if (items == null)
                return false;

            return items.All(item => HasItem(item.Key, item.Value));
        }

        /// <summary>
        /// Для удаления устаревших/несуществующих сущностей
        /// </summary>
        /// <param name="key"></param>
        public void RemoveEntry(string key)
        {
            Data.Currency.Remove(key);
        }


        #region Currency

        private List<StockTransactionScheme> _pendingTransactions;

        /// <summary>
        /// Получить список материалов, которые лежат на складе
        /// </summary>
        public IReadOnlyDictionary<string, int> Currency
        {
            get => Data.Currency;
        }

        /// <summary>
        /// Получить список материалов, которые лежат на временном складе
        /// </summary>
        public IReadOnlyList<StockTransactionScheme> PendingTransactions => _pendingTransactions;

        private int NextTransactionIndex()
        {
            SetKeyDirty("TransactionIndex");
            return Data.TransactionIndex++;
        }

        public IEnumerable<KeyValuePair<string, int>> GetPendingTransactionsSumm()
        {
            var output = new Dictionary<string, int>();
            foreach(var tr in PendingTransactions)
                foreach (var operation in tr.Operations)
                    output.SafeAdd(operation.Id, operation.Value * (int)operation.Type);
            return output;
        }
        /// <summary>
        /// Возвращает кол-во заданного материала на _pendingTransactions
        /// </summary>
        /// <param name="id">Идентификатор материала</param>
        public int PendingCount(string id)
        {
            if (PendingTransactions.Any())
                return GetPendingTransactionsSumm().First(x => x.Key == id).Value;
            else
                return 0;
        }

        public StockTransactionScheme CreateTransaction(List<TransactionOperation> operations, GameeventParamsContainer @params, TransactionType type, string mechanickTag)
        {
            var transaction = new StockTransactionScheme(NextTransactionIndex(), operations, @params, type, mechanickTag);
            _pendingTransactions.Add(transaction);
            return transaction;
        }

        /// <summary>
        /// Возвращает true, если материал с идентификатором _id в кол-ве count есть на временном складе
        /// </summary>
        private bool HasPendingItem(string id, int count)
        {
            return PendingTransactions.SelectMany(tr => tr.OperationSumm()).Any(x => x.Key == id && x.Value == count);
        }

        /// <summary>
        /// Возвращает true, если список материалов есть на временном складе
        /// </summary>
        private bool HasPendingItems(IEnumerable<KeyValuePair<string, int>> items)
        {
            return items.All(item => HasPendingItem(item.Key, item.Value));
        }


        public void Submit(int index)
        {
            var transaction = PendingTransactions.FirstOrDefault(x => x.Index == index);
            if (transaction != null)
            {
                _pendingTransactions.Remove(transaction);
                foreach (var entry in transaction.OperationSumm())
                {
                    Data.Currency.SafeAdd(entry.Key, entry.Value);
                    MessageBroker.Default.Publish(new StockChangedSignal(entry.Key, entry.Value));
                }
            }
        }
        #endregion
    }
}