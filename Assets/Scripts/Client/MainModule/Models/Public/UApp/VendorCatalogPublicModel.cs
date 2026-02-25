using UApp.Client.DataModels.Public.Scheme;
using UApp.Core.DataModels.Public;

namespace UApp.Client.DataModels.Public
{
    public class VendorCatalogPublicModel : BasePublicModel<VendorCatalogPublicScheme>
    {
        public override string DataName => "vendorcatalog";
    }
}