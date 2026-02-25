using NaughtyAttributes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UApp.Core.DataModels.Public.Schemes;
using UnityEngine;
using Utility;

namespace UApp.Client.DataModels.Public.Scheme
{
    public abstract class BaseStockablePublicItem : IPublicScheme
    {
        [SerializeField, JsonIgnore] private string _id;
        [SerializeField, JsonProperty] protected bool issellable;
        [SerializeField, JsonProperty] protected bool isbuyable;
        [SerializeField, JsonProperty] protected string type;

        [JsonIgnore, ShowNativeProperty] public string ID => _id;
        [JsonIgnore, ShowNativeProperty] public string Title => $"item:ttl:{ID}";
        [JsonIgnore, ShowNativeProperty] public string Description => $"item:dsc:{ID}";
        [JsonIgnore] public string RawType => type;

        [JsonIgnore]
        public bool IsSellable => issellable;
        //{
        //    get
        //    {
        //        if (issellable.HasValue)
        //            return issellable.Value;
        //        else
        //            return false;
        //    }
        //}

        [JsonIgnore]
        public bool IsBuyable => isbuyable;
        //{
        //    get
        //    {
        //        if (isbuyable.HasValue)
        //            return isbuyable.Value;
        //        else
        //            return false;
        //    }
        //}

        /// <summary>
        /// Ціна продажу матеріала
        /// </summary>
        [SerializeField, JsonProperty("stockCost")]
        private string _rawSellPrice;
        [JsonIgnore]
        public KeyValuePair<string, float> SellPrice;

        /// <summary>
        /// Ціна купівлі матеріалу 
        /// </summary>
        [SerializeField, JsonProperty("hardCost")]
        private string _rawBuyPrice;
        [JsonIgnore]
        public KeyValuePair<string, float> BuyPrice;

        /// <summary>
        /// Базова цінність матеріалу в софтвалюті
        /// Використовується в розрахунках
        /// </summary>
        [SerializeField, JsonProperty("baseCost")]
        private string _rawPrice;
        [JsonIgnore]
        public KeyValuePair<string, int> BasePrice;

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(this._rawSellPrice))
                    this.SellPrice = RawDataConverter.ToStringFloatPairs(this._rawSellPrice)[0];
                if (!string.IsNullOrEmpty(this._rawBuyPrice))
                    this.BuyPrice = RawDataConverter.ToStringFloatPairs(this._rawBuyPrice)[0];
                if (!string.IsNullOrEmpty(this._rawPrice))
                    this.BasePrice = RawDataConverter.ToStringIntPairs(this._rawPrice)[0];
            }
            catch (Exception ex)
            {
                Debug.LogError($"Parse stockable price fail by :{ex.Message}");
            }
        }
        public void SetID(string id)
        {
            this._id = id;
        }
        public void SetRawType(string type)
        {
            this.type = type;
        }
    }
}
