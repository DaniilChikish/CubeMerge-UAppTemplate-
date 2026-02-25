using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UApp.Client.DataModels.Private;
using UApp.Client.DataModels.Private.Schemes;
using UApp.Client.Providers;
using UApp.Client.Services;
using UApp.Client.Signals;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UniRx;
using UnityEngine;
using Utility;

namespace UApp.Client.Managers
{
    /// <summary>
    /// Менеджер склада. Инициализирует складские сервисы
    /// </summary>
    public class StockManager : BaseAsyncBootable, IStockManager
    {
        protected ITimeManager timeManager;
        protected IRuntimeModelProvider privateModelProvider;
        protected IPublicModelProvider publicModelProvider;
        protected override List<Type> Dependencies => new List<Type> { typeof(ISyncManager), typeof(ITransactionValidationService) };

        private IStockModelForService _model;
        private ICurrencyProvider _currencyProvider;
        private IStockCapacityService _capacityService;
        private IAuthenticationManager _authenticationManager;
        private ITransactionValidationService _validationService;

        public IStockModel Currency => _model;
        public string MechanickTag => "Warehouse";

        public StockManager(
            ITimeManager timeManager,
            IRuntimeModelProvider privateModelProvider,
            IPublicModelProvider publicModelProvider,
            ICurrencyProvider itemProvider,
            IStockCapacityService capacityService,
            IAuthenticationManager authenticationManager,
            ITransactionValidationService validationService) : base()
        {
            this.timeManager = timeManager;
            this.privateModelProvider = privateModelProvider;
            this.publicModelProvider = publicModelProvider;
            _currencyProvider = itemProvider;
            _capacityService = capacityService;
            _authenticationManager = authenticationManager;
            _validationService = validationService;
        }
        public override async UniTask InitializeAsync()
        {
            _model = privateModelProvider.Get<IStockModelForService>();
            _validationService.RegisterClient(SetValidationResult, _model);
            CleanDeprecatedItems();
        }
        private void CleanDeprecatedItems()
        {
            var listToDelete = _model.Currency.Where(x => !_currencyProvider.IsCurrency(x.Key)).ToList();
            foreach (var entry in listToDelete)
            {
                _model.RemoveEntry(entry.Key);
                Log($"StockManager: Deprecated stock entry '{entry.Key}' removed");
            }
        }

        /// <summary>
        /// Добавляет материал ID в заданном кол-ве count в обычный склад.
        /// Метод посылает сигнал StockChangedSignal если параметр silent = false
        /// </summary>
        /// <param name="id">Идентификатор материала</param>
        /// <param name="count">Кол-во материала</param>
        /// <param name="mechanickTag">Тазвание механики куда было потрачено</param>
        /// <param name="silent">Тихий режим. Если true, то сигнал StockChangedSignal не формируется</param>
        public void AddCurrencyAsReward(string id, int count, string mechanickTag, bool silent = false)
        {
            var @params = new GameeventParamsContainer()
                .Add(EventParams.Amount, count)
                .Add(EventParams.ID, id)
                .Add(EventParams.Mechanick, mechanickTag);

            _validationService.SendTransaction(
                _model.CreateTransaction(new List<TransactionOperation>()
                    {
                        new TransactionOperation(id, count, OperationType.Debit)
                    }, @params, TransactionType.CurrencyReward, mechanickTag)
                );

            MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.ItemGet, @params));
        }


        public void SetValidationResult(bool isValid, int index)
        {
            if (isValid)
            {
                _model.Submit(index);
                Log("Transaction: " + index + " valid", level: LogLevel.Verbose);
            }
            else
            {
                LogError("Transaction: " + index + " is not valid!");
            }

        }

        /// <summary>
        /// Добавляет сразу набор материалов в обычный склад
        /// После добавления всех материалов на склад формирует сигнал StockChangedSignal
        /// </summary>
        /// <param name="items">Словарь материалов, где ключ - это идентифкатор материала, а значение - кол-во материала</param>
        /// <param name="mechanickTag">Тазвание механики куда было потрачено</param>
        public void AddCurrencyAsReward(IEnumerable<KeyValuePair<string, int>> items, string mechanickTag, bool cumulativeGameevent = false)
        {
            var operations = new List<TransactionOperation>();
            foreach (var item in items)
            {
                operations.Add(new TransactionOperation(item.Key, item.Value, OperationType.Debit));
                if (!cumulativeGameevent)
                {
                    MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.ItemGet, new GameeventParamsContainer()
                        .Add(EventParams.ID, item.Key)
                        .Add(EventParams.Amount, item.Value)
                        .Add(EventParams.Mechanick, mechanickTag)));
                }
            }

            var @params = new GameeventParamsContainer()
                .Add(EventParams.ItemsGet, items)
                .Add(EventParams.Mechanick, mechanickTag);

            _validationService.SendTransaction(
                _model.CreateTransaction(operations, @params, TransactionType.CurrencyReward, mechanickTag)
                );

            if (cumulativeGameevent)
            {
                MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.ItemGet, @params));
            }
        }


        /// <summary>
        /// Добавляет сразу набор материалов в обычный склад
        /// После добавления всех материалов на склад формирует сигнал StockChangedSignal
        /// </summary>
        /// <param name="items">Словарь материалов, где ключ - это идентифкатор материала, а значение - кол-во материала</param>
        /// <param name="mechanickTag">Тазвание механики куда было потрачено</param>
        public void AddCurrencyAsPurchase(IEnumerable<KeyValuePair<string, int>> items, string mechanickTag, GameeventParamsContainer @params)
        {
            var operations = new List<TransactionOperation>();
            foreach (var item in items)
            {
                operations.Add(new TransactionOperation(item.Key, item.Value, OperationType.Debit));
            }

            _validationService.SendTransaction(
                _model.CreateTransaction(operations, @params, TransactionType.CurrencyPurchase, mechanickTag)
                );

            MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.ItemGet, @params));
        }

        /// <summary>
        /// Снимает со склада определенное кол-во материала. 
        /// Метод посылает сигнал StockChangedSignal если параметр silent = false
        /// </summary>
        /// <param name="id">Идентификатор материала</param>
        /// <param name="count">Кол-во материала</param>
        /// <param name="mechanickTag">Тазвание механики куда было потрачено</param>
        /// <param name="silent">Тихий режим. Если true, то сигнал StockChangedSignal не формируется</param>
        public bool TakeCurrency(string id, int count, string mechanickTag, bool silent = false)
        {
            if (count <= 0)
                return true;

            if (!_model.Currency.ContainsKey(id))
            {
                LogError($"There is no required item '{id}' in the stock in items. Tag:{mechanickTag}");
                return false;
            }
            if (_model.Currency[id] < count)
            {
                LogError($"There is not enough requested quantity for '{id}' in stock in items. Tag:{mechanickTag}");
                return false;
            }

            var type = _currencyProvider.IsHard(id) ? TransactionType.HardCurrencySpent : TransactionType.SoftCurrencySpent;
            var @params = new GameeventParamsContainer()
                .Add(EventParams.Amount, count)
                .Add(EventParams.ID, id)
                .Add(EventParams.Mechanick, mechanickTag);

            _validationService.SendTransaction(
                _model.CreateTransaction(new List<TransactionOperation>()
                    {
                        new TransactionOperation(id, count, OperationType.Credit)
                    }, @params, type, mechanickTag)
                );

            MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.ItemSpent, @params));

            return true;
        }

        /// <summary>
        /// Снимает сразу набор материалов с обычного склада
        /// После снятия материалов со склада формируется сигнал StockChangedSignal
        /// </summary>
        /// <param name="items">Словарь материалов, где ключ - это идентифкатор материала, а значение - кол-во материала</param>
        /// <param name="mechanickTag">Тазвание механики куда было потрачено</param>
        public bool TakeCurrency(IEnumerable<KeyValuePair<string, int>> items, string mechanickTag)
        {
            if (!_model.HasItems(items))
            {
                LogError($"There are not enough items in stock! Tag:{mechanickTag}");
                return false;
            }

            var type = items.Any(x => _currencyProvider.IsHard(x.Key)) ? TransactionType.HardCurrencySpent : TransactionType.SoftCurrencySpent;

            var operations = new List<TransactionOperation>();
            foreach (var item in items)
            {
                operations.Add(new TransactionOperation(item.Key, item.Value, OperationType.Credit));
            }

            var @params = new GameeventParamsContainer()
                .Add(EventParams.ItemsGet, items)
                .Add(EventParams.Mechanick, mechanickTag);

            _validationService.SendTransaction(
                _model.CreateTransaction(operations, @params, type, mechanickTag)
                );

            MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.ItemGet, @params));

            return true;
        }

        public bool BuyMaterialByHard(string materialId, int count, Vector3 clickPosition, string mechanickTag)
        {
            var cost = _currencyProvider.GetBuyPrice(materialId, count);

            if (!_model.Currency.ContainsKey(cost.Key))
            {
                LogError($"There is no required item '{cost.Key}' in the stock in items. Tag:{mechanickTag}");
                return false;
            }
            if (_model.Currency[cost.Key] < cost.Value)
            {
                LogError($"There is not enough requested quantity for '{cost.Key}' in stock in items. Tag:{mechanickTag}");
                return false;
            }

            var @params = new GameeventParamsContainer()
                .Add(EventParams.Amount, count)
                .Add(EventParams.ID, materialId)
                .Add(EventParams.Mechanick, mechanickTag)
                .Add(EventParams.CurrencyISO, cost.Key)
                .Add(EventParams.Price, cost.Value);

            _validationService.SendTransaction(
                _model.CreateTransaction(new List<TransactionOperation>()
                    {
                            new TransactionOperation(cost.Key, cost.Value, OperationType.Credit),
                        new TransactionOperation(materialId, count, OperationType.Debit)
                    }, @params, TransactionType.HardToSoftExchange, mechanickTag)
                );

            MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.ItemBuy, @params));
            MessageBroker.Default.Publish(new SpentSignal(new Dictionary<string, int> { { cost.Key, cost.Value } }, MechanickTag, clickPosition));

            return true;
        }
        public bool BuyMaterialsByHard(List<KeyValuePair<string, int>> pairs, Vector3 clickPosition, string mechanickTag)
        {
            var cost = _currencyProvider.GetBundleBuyPrice(pairs);

            if (!_model.HasItems(cost))
            {
                LogError($"There is no required items in the stock. Tag:{mechanickTag}");
                return false;
            }

            var @params = new GameeventParamsContainer()
                .Add(EventParams.ItemsGet, pairs)
                .Add(EventParams.Mechanick, mechanickTag);
            if (cost.Count() == 1)
            {
                @params.Add(EventParams.CurrencyISO, cost.First().Key)
                    .Add(EventParams.Price, cost.First().Value);
            }
            else
            {
                @params.Add(EventParams.ItemsSpent, cost);
            }

            var operations = new List<TransactionOperation>();
            foreach (var item in cost)
            {
                operations.Add(new TransactionOperation(item.Key, item.Value, OperationType.Credit));
            };

            foreach (var item in pairs)
            {
                operations.Add(new TransactionOperation(item.Key, item.Value, OperationType.Debit));
            }

            _validationService.SendTransaction(
                _model.CreateTransaction(operations, @params, TransactionType.HardToSoftExchange, mechanickTag)
                );

            MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.ItemsBundleBuy, @params));
            MessageBroker.Default.Publish(new SpentSignal(cost, MechanickTag, clickPosition));

            return true;
        }
    }
}