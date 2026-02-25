using System;
using UApp.Client.DataModels.Private;
using UApp.Client.DataModels.Private.Schemes;
using UApp.Core.Main.Interfaces;

namespace UApp.Client.Services
{
    public interface ITransactionValidationService : IAsyncBootable
    {
        void RegisterClient(Action<bool, int> onValidationComplete, IStockModelForService model);
        void SendTransaction(StockTransactionScheme transaction);
    }
}
