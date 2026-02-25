namespace UApp.Core.Purchasing.Interfaces
{
    /// <summary>
    /// Интерфейс компонента <see cref="IPurchaseAdapter"/> для нотификации о совершенной покупке
    /// Для учета, аналитики и прочего
    /// </summary>
    public interface IPurchaseNotifier
    {
        /// <summary>
        /// Послать событие о совершенной покупке
        /// </summary>
        /// <param name="currentProcess"></param>
        void Notify(PurchasingProcess currentProcess);
    }
}
