using UnityEngine.Purchasing;

namespace UApp.Core.Purchasing.Interfaces
{
    public interface IPurchaseProduct
    {
        /// <summary>
        /// Идентификатор продукта, который покупается
        /// </summary>
        string ProductID { get; }
        /// <summary>
        /// Тип продукта. Определяет метод обработки покупки
        /// </summary>
        ProductType Type { get; }
        /// <summary>
        /// Токен продукта для использования в магазине
        /// Идентификатор в IAP catalog. 
        /// (Если все равно не понятно, читайте доку по unity IAP)
        /// </summary>
        string Token { get; }
        /// <summary>
        /// В кожного оффера є свій ордер. 
        /// Він потрібен для того, що би сортирувати оффери по порядку в банку
        /// </summary>
        int Order { get; }

        /// <summary>
        /// Контент. который будет начисляться игроку на склад после покупки
        /// </summary>
        string Reward { get; }
    }
}