using Cysharp.Threading.Tasks;
using System;
using UApp.Client.DataModels.Private;
using UApp.Client.DataModels.Private.Schemes;
using UApp.Core.Main;
using Zenject;

namespace UApp.Client.Services
{
    public class LocalTransactionValidationService : BaseAsyncBootable, IInitializable, ITransactionValidationService
    {
        private Action<bool, int> _onValidationComplete;

        public override async UniTask InitializeAsync()
        {
        }

        public void RegisterClient(Action<bool, int> onValidationComplete, IStockModelForService model)
        {
            _onValidationComplete = onValidationComplete;
        }

        public void SendTransaction(StockTransactionScheme transaction)
        {
            _onValidationComplete(true, transaction.Index);
        }
    }
}
