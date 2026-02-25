using UApp.Core.Main.Interfaces;
using System;
using UniRx;
using UnityEngine.Purchasing;

namespace UApp.Core.Purchasing.Interfaces
{
    public interface IPurchaseAdapter : IAsyncBootable
    {
        void Initialize(Action<Product, string, bool> onComplete, Action<Product, PurchaseErrorCode, string, string> onFail);
        BoolReactiveProperty Ready { get; }
        bool IsPurchaseInProgress { get; }
        ProductMetadata GetProductMeta(string iapToken);
        string GetLocalizedPrice(string iapToken);
        bool Purchase(string productId, string iapToken);
    }
}