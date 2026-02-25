using UApp.Core.DataModels.Public.Schemes;
using System;
using System.Collections.Generic;
using Utility;

namespace UApp.Client.DataModels.Public.Scheme
{
    public class VendorCatalogPublicScheme : Dictionary<int, VendorCatalog>, IPublicScheme
    {
       
    }

    [Serializable]
    public class VendorCatalog : IPublicScheme
    {
       public SerializableDictionary<int, VendorCatalogOffer> SellOffers;
       public SerializableDictionary<int, VendorCatalogOffer> BuyOffers;
    }

    [Serializable]
    public class VendorCatalogOffer : IPublicScheme
    {
        public string ItemID;
        public int ItemCount;
        public float ItemPrice;
    }
}
