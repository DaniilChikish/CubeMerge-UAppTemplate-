using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UApp.Client.DataModels.Public;
using UApp.Client.DataModels.Public.Scheme;
using UApp.Client.Providers;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UnityEngine;
using Utility;
using Zenject;

namespace UApp.Client.DataModels.Providers
{
    public class ItemProvider : BaseAsyncBootable, IInitializable, IItemProvider, ICurrencyProvider
    {
        private CurrencyPublicModel _currencyModel;
        private IPublicModelProvider _publicModelProvider;

        protected CurrencysPublicScheme Currencys => _currencyModel.Content;

        protected override List<Type> Dependencies => new List<Type>(base.Dependencies) { typeof(IPublicModelProvider) };

        public ItemProvider(IPublicModelProvider publicModelProvider) : base()
        {
            _publicModelProvider = publicModelProvider;
        }
        public async override UniTask InitializeAsync()
        {
            _currencyModel = _publicModelProvider.Get<CurrencyPublicModel>();
        }

        #region CommonProperties
        public bool IsStockable(string itemID)
        {
            return Currencys.ContainsKey(itemID);
        }

        public bool IsViewInStock(string itemID)
        {
            return (IsCurrency(itemID) && Currencys[itemID].IsReal);
        }

        public bool IsSellable(string itemID)
        {
            return IsCurrency(itemID) && Currencys[itemID].IsSellable;
        }
        public bool IsBuyable(string itemID)
        {
            return IsCurrency(itemID) && Currencys[itemID].IsBuyable;
        }
        public KeyValuePair<string, float> GetSellPrice(string itemID)
        {
            if (Currencys.ContainsKey(itemID))
                return Currencys[itemID].SellPrice;
            throw new Exception("ItemProvider: Undefined item found");
        }
        public KeyValuePair<string, int> GetSellPrice(string itemID, int count)
        {
            if (Currencys.ContainsKey(itemID))
            {
                var one = GetSellPrice(itemID);
                return new KeyValuePair<string, int>(one.Key, Mathf.CeilToInt(one.Value * count));
            }
            else
                throw new Exception("ItemProvider: Item is not currency. Bundled transactions restricted");
        }

        public KeyValuePair<string, float> GetBuyPrice(string itemID)
        {
            if (Currencys.ContainsKey(itemID))
                return Currencys[itemID].BuyPrice;
            throw new Exception("ItemProvider: Undefined item found");
        }
        public KeyValuePair<string, int> GetBuyPrice(string itemID, int count)
        {
            if (Currencys.ContainsKey(itemID))
            {
                var one = GetBuyPrice(itemID);
                return new KeyValuePair<string, int>(one.Key, Mathf.CeilToInt(one.Value * count));
            }
            else
                throw new Exception("ItemProvider: Item is not currency. Bundled transactions restricted");
        }

        public string GetTitle(string itemID)
        {
            if (Currencys.ContainsKey(itemID))
                return Currencys[itemID].Title;
            throw new Exception("ItemProvider: Undefined item found");
        }

        public string GetDescription(string itemID)
        {
            if (Currencys.ContainsKey(itemID))
                return Currencys[itemID].Description;
            throw new Exception("ItemProvider: Undefined item found");
        }
        #endregion

        #region Currency
        /// <summary>
        /// Указаный ID является материалом
        /// </summary>
        public bool IsCurrency(string itemID)
        {
            return Currencys.ContainsKey(itemID);
        }

        public bool IsHard(string itemID)
        {
            if (!IsCurrency(itemID))
                return false;

            return Currencys[itemID].Type == CurrencyType.Hard;
        }
        public List<string> Select(Func<KeyValuePair<string, CurrencyPublicItem>, bool> predicate)
        {
            return Currencys.Where(predicate).Select(x => x.Key).ToList();
        }

        public CurrencyPublicItem GetCurrencySheme(string itemID)
        {
            if (IsCurrency(itemID))
                return Currencys[itemID];
            return null;
        }

        public IEnumerable<KeyValuePair<string, int>> GetBundleBuyPrice(List<KeyValuePair<string, int>> pairs)
        {
            if (pairs.All(x => Currencys.ContainsKey(x.Key)))
            {
                var output = new Dictionary<string, int>();
                foreach (var pair in pairs)
                {
                    output.SafeAdd(pair.Key, pair.Value);
                }
                return output;
            }
            else
                throw new Exception("ItemProvider: Item is not currency. Bundled transactions restricted");
        }
        #endregion
    }
}