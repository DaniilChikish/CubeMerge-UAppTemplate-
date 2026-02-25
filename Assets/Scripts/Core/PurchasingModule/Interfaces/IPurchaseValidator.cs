using System;

namespace UApp.Core.Purchasing.Interfaces
{
    public interface IPurchaseValidator
    {
        void Validate(IPurchaseValidateRequest request, Action<IPurchaseValidateResult> onCompleteAction);
    }
}
