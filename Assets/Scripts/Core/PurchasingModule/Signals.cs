namespace UApp.Core.Purchasing.Signals
{
    public class PurchaseProcessInited
    {
        public string ProductId;
        public string IapToken;
    }

    public class PurchaseProcessSuccess
    {
        public string ProductId;
        public string IapToken;
    }

    public class PurchaseProcessFail
    {
        public string ProductId;
        public string IapToken;
        public PurchaseErrorCode ErrorCode;
    }
}
