using UApp.Client.DataModels.Public.Scheme;
using UApp.Core.DataModels.Public;

namespace UApp.Client.DataModels.Public
{
    public class CurrencyPublicModel : BasePublicModel<CurrencysPublicScheme>
    {
        public override string DataName => "currencys";
    }
}