namespace UApp.Core.Purchasing
{
    public enum PurchasingStatus
    {
        None,
        Initiated,
        Validation,
        Success,
        Fail
    }

    public enum PurchaseErrorCode
    {
        //same as PurchaseFailureReason
        PurchasingUnavailable = 0,
        ExistingPurchasePending = 1,
        ProductUnavailable = 2,
        SignatureInvalid = 3,
        UserCancelled = 4,
        PaymentDeclined = 5,
        DuplicateTransaction = 6,
        Unknown = 7,
        //additional
        ValidationFail = 8,
        UnknownPurchaseKey = 9,
        ServiceNotReady = 10
    }
}