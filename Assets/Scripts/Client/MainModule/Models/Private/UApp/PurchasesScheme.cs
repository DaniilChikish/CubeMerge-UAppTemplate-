using UApp.Core.DataModels.Private.Schemes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using Utility.Extensions.Json;

namespace UApp.Client.Models.Private.Schemes
{
    /// <summary>
    /// Приватна схема, котра хранить в собі данні про 
    /// маніпуляції гравця із оффреами банка та акцій
    /// </summary>
    [Serializable]
    public class PurchasesScheme : BasePrivateModelScheme
    {
        /// <summary>
        /// Список із офферами, котрі купив гравець
        /// </summary>
        public List<IPurchaseScheme> PurchasesList = new List<IPurchaseScheme>();

        /// <summary>
        /// Список TrailPasses, котрі придбав гравець
        /// </summary>
        [Obsolete]
        public List<int> PurchasedTrailPasses = new List<int>();

        protected override Dictionary<string, object> SerializeProperties()
        {
            return new Dictionary<string, object>
            {
                ["PurchasesList"] = PurchasesList.Select(x => x.Serialize()).ToList()
            };
        }

        protected override void DeserializeProperties(Dictionary<string, object> data)
        {
            PurchasesList = new List<IPurchaseScheme>();
            var list = GetValue<List<Dictionary<string, object>>>("PurchasesList", data);
            foreach (var item in list)
            {
                IPurchaseScheme unit = null;
                if (item.ContainsKey("OfferType"))
                {
                    unit = new PurchaseScheme();
                }
                unit.Deserialize(item);
                PurchasesList.Add(unit);
            }
        }
    }


    /// <summary>
    /// Схема, котра буде хранити в собі данні маніпуляції гравця із оффером
    /// Наприклад, кількість покупок поточно офферу і т.д.
    /// </summary>
    [Serializable]
    public class PurchaseScheme : BasePrivateModelScheme, IPurchaseScheme
    {
        /// <summary>
        /// Key оффера
        /// </summary>
        public string Id { get; private set; }

        /// <summary>
        /// Кількість покупок поточного офферу гравцем
        /// </summary>
        public int BuyCount { get; private set; }

        /// <summary>
        /// Час останньої купівлі поточного офферу
        /// </summary>
        public long LastBuyTime { get; private set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public PurchasePrivateModel.OfferTypes OfferType { get; private set; }

        // Constructor
        public PurchaseScheme() { }
        // Constructor
        public PurchaseScheme(string id)
        {
            Id = id;
        }

        /// <summary>
        /// Збільшити кількість покупок вказаного офферу
        /// </summary>
        public void IncreaseBuy(long timeBuy = 0, int count = 1)
        {
            BuyCount += count;
            LastBuyTime = timeBuy;
            OfferType = PurchasePrivateModel.OfferTypes.BankOffer;
        }

        protected override Dictionary<string, object> SerializeProperties()
        {
            return new Dictionary<string, object>
            {
                ["Id"] = Id,
                ["BuyCount"] = BuyCount,
                ["LastBuyTime"] = LastBuyTime,
                ["OfferType"] = OfferType
            };
        }

        protected override void DeserializeProperties(Dictionary<string, object> data)
        {
            Id = data.GetJsonValue<string>("Id");
            BuyCount = data.GetJsonValue<int>("BuyCount");
            LastBuyTime = data.GetJsonValue<int>("LastBuyTime");
            OfferType = data.GetJsonValue<PurchasePrivateModel.OfferTypes>("OfferType");
        }
    }

    public interface IPurchaseScheme
    {
        string Id { get; }
        int BuyCount { get; }
        long LastBuyTime { get; }
        void IncreaseBuy(long timeBuy = 0, int count = 1);
        Dictionary<string, object> Serialize();
        void Deserialize(Dictionary<string, object> data);
    }
}