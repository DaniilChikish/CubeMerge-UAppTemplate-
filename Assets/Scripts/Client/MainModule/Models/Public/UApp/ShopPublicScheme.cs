using UApp.Core.DataModels.Public.Schemes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;

namespace UApp.Client.DataModels.Public.Schemes
{
    public class ShopPublicScheme : List<ShopOffer>, IPublicScheme
    {

    }

    [Serializable]
    public class ShopOffer : IPublicScheme
    {
        [JsonProperty("id")]
        public string Id;
        [JsonProperty("category")]
        public ShopCategory Category;
        [JsonProperty("priceType")]
        public ShopCategoryCurrency PriceType;
        [JsonProperty("priceValue")]
        public string PriceValue;

        [JsonProperty("rewardKey")]
        public string RewardKey;
        [JsonProperty("mainImage")]
        public string MainImage;

        [JsonProperty("countPercent")] 
        public int CountPercent = 100;
        [JsonProperty("startDate")]
        public string _rawStartDate;
        [JsonProperty("expirationDate")] 
        public string _rawExpirationDate;

        [JsonIgnore]
        public DateTime StartDate { get; private set; }
        [JsonIgnore]
        public DateTime ExpirationDate { get; private set; }
        [JsonIgnore]
        public string Name => $"shopOffer:name:{Id}";
        [JsonIgnore]
        public string Description => $"shopOffer:description:{Id}";
        [JsonIgnore]
        public bool HasExpirationDate => Category == ShopCategory.Deals || Category == ShopCategory.Bundles;
 
        [JsonIgnore]
        public bool HasBonus => CountPercent > 100;

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            if (!string.IsNullOrEmpty(_rawStartDate))
            {
                StartDate = DateTime.Parse(_rawStartDate, null, DateTimeStyles.RoundtripKind);
            }
            if (!string.IsNullOrEmpty(_rawExpirationDate))
            {
                ExpirationDate = DateTime.Parse(_rawExpirationDate, null, DateTimeStyles.RoundtripKind);
            }
        }
    }

    public enum ShopCategory
    {
        Deals,
        Gold,
        Cards,
        Chests,
        Bundles,
        Free
    }

    public enum ShopCategoryCurrency
    {
        Soft,
        Hard,
        Real,
    }

    public enum ShopOfferItemType
    {
        Stuff,
        Currency,
        Lootbox,
    }
}