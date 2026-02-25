using System.Collections.Generic;
using UApp.Client.DataModels.Private;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UnityEngine;

namespace UApp.Client.Managers
{
    public interface IStockManager : IAsyncBootable
    {
        IStockModel Currency { get; }
        void AddCurrencyAsReward(string id, int count, string mechanickTag, bool silent = false);      
        void AddCurrencyAsReward(IEnumerable<KeyValuePair<string, int>> items, string mechanickTag, bool cumulativeGameevent = false);
        void AddCurrencyAsPurchase(IEnumerable<KeyValuePair<string, int>> items, string mechanickTag, GameeventParamsContainer @params);
        bool TakeCurrency(string id, int count, string mechanickTag, bool silent = false);
        bool TakeCurrency(IEnumerable<KeyValuePair<string, int>> items, string mechanickTag);
        bool BuyMaterialByHard(string materialId, int count, Vector3 clickPosition, string mechanickTag);
        bool BuyMaterialsByHard(List<KeyValuePair<string, int>> pairs, Vector3 clickPosition, string mechanickTag);
    }
}
