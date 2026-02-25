using UApp.Client.DataModels.Public.Schemes;
using UApp.Core.DataModels.Public;
using System.Collections.Generic;
using System.Linq;

namespace UApp.Client.DataModels.Public
{
    public class ShopPublicModel : BasePublicModel<ShopPublicScheme>
    {
        public override string DataName => "shop";
        public override bool ContainsInCMS => true;

        public bool TryGetOffersByCategory(ShopCategory category, out IReadOnlyList<ShopOffer> list)
        {
            list = Content.Where(x => x.Category == category)?.ToList();
            return list != null && list.Any();
        }
    }
}