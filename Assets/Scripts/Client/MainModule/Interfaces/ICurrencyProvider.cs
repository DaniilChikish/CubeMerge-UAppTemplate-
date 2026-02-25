using UApp.Client.DataModels.Public.Scheme;
using System;
using System.Collections.Generic;

namespace UApp.Client.Providers
{
    /// <summary>
    /// Интерфейс сервиса для отобрадения инормации о материалах
    /// </summary>
    public interface ICurrencyProvider : IItemProvider
    {
        /// <summary>
        /// Указаный ID является валютой
        /// </summary>
        bool IsCurrency(string itemID);

        /// <summary>
        /// Указаный ID является хардвалютой
        /// </summary>
        /// <param name="materialID"></param>
        /// <returns></returns>
        bool IsHard(string itemID);
        CurrencyPublicItem GetCurrencySheme(string itemID);

        /// <summary>
        /// Получить цену продажи определеного количества материала
        /// </summary>
        /// <param name="itemID"></param>
        /// <returns></returns>
        KeyValuePair<string, int> GetSellPrice(string itemID, int count);

        /// <summary>
        /// Получить цену покупки определеного количества материала
        /// </summary>
        /// <param name="itemID"></param>
        /// <returns></returns>
        KeyValuePair<string, int> GetBuyPrice(string itemID, int count);
        IEnumerable<KeyValuePair<string, int>> GetBundleBuyPrice(List<KeyValuePair<string, int>> pairs);
        List<string> Select(Func<KeyValuePair<string, CurrencyPublicItem>, bool> predicate);
    }
}
