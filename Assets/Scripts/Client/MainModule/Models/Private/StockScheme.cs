using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using UApp.Core.DataModels.Private.Schemes;
using UApp.Core.Main.Signals;
using Utility;
using Utility.Extensions.Json;

namespace UApp.Client.DataModels.Private.Schemes
{
    /// <summary>
    /// Класс помощник, для сериализации/десириализации класса StockModel
    /// </summary>
    [Serializable]
    public class StockScheme : BasePrivateModelScheme
    {
        /// <summary>
        /// Обычный склад игрока. Ключ - строковой идентификатор, значение - кол-во материала на складе
        /// </summary>
        public Dictionary<string, int> Currency = new Dictionary<string, int>();
        public int TransactionIndex = 0;

        /// <summary>
        /// Уровень склада
        /// </summary>
        public int Level = 0;
        public override Dictionary<string, object> GetDirtyData()
        {
            var result = new Dictionary<string, object>
            {
                ["Currency"] = Currency,
                ["TransactionIndex"] = TransactionIndex,
                ["Level"] = Level
            };

            return result;
        }



        protected override Dictionary<string, object> SerializeProperties()
        {
            return new Dictionary<string, object>
            {
                ["Currency"] = Currency,
                ["TransactionIndex"] = TransactionIndex,
                ["Level"] = Level
            };
        }

        protected override void DeserializeProperties(Dictionary<string, object> data)
        {
            Currency = GetValue<Dictionary<string, int>>("Currency", data);
            if (Currency == null) 
                Currency = new Dictionary<string, int>();

            TransactionIndex = GetValue<int>("TransactionIndex", data);
            Level = GetValue<int>("Level", data);
        }
    }
    public class StockTransactionScheme : IPrivateModelSchemeReadOnly
    {
        private List<TransactionOperation> _operations;
        private GameeventParamsContainer _params;

        public int Index { get; private set; }
        public string Tag { get; private set; }
        public TransactionType Type { get; private set; }
        public IReadOnlyList<TransactionOperation> Operations => _operations;

        public StockTransactionScheme()
        {
            
        }

        public StockTransactionScheme(int index, List<TransactionOperation> operations, GameeventParamsContainer @params, TransactionType type,  string mechanickTag)
        {
            _operations = operations;
            _params = @params;
            Index = index;
            Type = type;
            Tag = mechanickTag;
        }

        public StockTransactionScheme(int index)
        {
            Index = index;
        }

        public Dictionary<string, object> Serialize()
        {
            return new Dictionary<string, object>()
            {
                ["Index"] = Index,
                ["Operations"] = _operations,
                ["Params"] = _params.GetAllToString(),
                ["Tag"] = Tag
            };
        }

        public void Deserialize(Dictionary<string, object> data)
        {
            Index = data.GetJsonValue<int>("Index");
            _operations = data.GetJsonValue<List<TransactionOperation>>("Operations");
            _params = data.GetJsonValue<GameeventParamsContainer>("Params");
            Tag =  data.GetJsonValue<string>("Tag");
        }

        public IEnumerable<KeyValuePair<string, int>> OperationSumm()
        {
            var dict = new Dictionary<string, int>();
            foreach (var operation in _operations)
            {
                dict.SafeAdd(operation.Id, operation.Value * (int)operation.Type);
            }
            return dict;
        }
    }

    [Serializable]
    public class TransactionOperation
    {
        /// <summary>
        /// Currency identifier
        /// </summary>
        [JsonProperty]public string Id { get;  set; }
        [JsonProperty]public int Value { get; set; }
        [JsonProperty]public OperationType Type { get;  set; } 

        /// <summary>
        /// New transaction
        /// </summary>
        /// <param name="id">currency identifier</param>
        /// <param name="count"></param>
        /// <param name="type"></param>
        public TransactionOperation(string id, int count, OperationType type)
        {
            Id = id;
            Value = count;
            Type = type;
        }

        public TransactionOperation()
        {
        }
    }

    public enum TransactionType
    {
        /// <summary>
        /// Заробили валюту (за перемогу в бою напр.)
        /// </summary>
        CurrencyReward,
        /// <summary>
        /// Витратили софтвалюту на певну операцію і грі.
        /// </summary>
        SoftCurrencySpent,
        /// <summary>
        /// Витратили хардвалюту на операцію
        /// </summary>
        HardCurrencySpent,
        /// <summary>
        /// Обміняли одну софтвалюту на іншу.
        /// </summary>
        SoftCurrencyExchange,
        /// <summary>
        /// Обміняли хардвалюту на софт.
        /// </summary>
        HardToSoftExchange,
        /// <summary>
        /// Купили валюту за реал.
        /// </summary>
        CurrencyPurchase
    }
    public enum OperationType
    {
        Debit = 1,
        Credit = -1
    }
}