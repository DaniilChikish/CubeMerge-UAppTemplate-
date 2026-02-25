using System;
using UniRx;
using UnityEngine.Purchasing;

namespace UApp.Core.Purchasing.Interfaces
{
    public interface IPurchaseManager
    {
        void Purchase(string productId);
        ProductMetadata GetProductMeta(string productId);
        string GetLocalizedPrice(string productId);
        string GetLocalizedPriceByToken(string iapToken);
        event Action<string> OnComplete;
        event Action<PurchaseErrorCode> OnFail;

        public bool IsPurchaseInProgress { get; }
        BoolReactiveProperty Initialized { get; }
    }
}
