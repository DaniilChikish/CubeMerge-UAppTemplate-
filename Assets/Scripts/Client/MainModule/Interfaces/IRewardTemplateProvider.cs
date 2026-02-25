using System.Collections.Generic;
using UApp.Client.UI.Components;
using UApp.Core.Main.Interfaces;

namespace UApp.Client.Providers
{
    public interface IRewardTemplateProvider : IAsyncBootable
    {
        bool Exist(string id);
        IEnumerable<KeyValuePair<string, int>> GenerateCurrencyReward(string id, int seed);
        IEnumerable<UnifiedStockableItemView> GiveReward(string id, string mechanikTag, int seed = 0);
        IEnumerable<UnifiedStockableItemView> GenerateRewardPreviev(string id, int seed = 0);
        IEnumerable<UnifiedStockableItemView> GiveReward(string id, float countMultiplier, string mechanikTag, int seed = 0);
    }
}
