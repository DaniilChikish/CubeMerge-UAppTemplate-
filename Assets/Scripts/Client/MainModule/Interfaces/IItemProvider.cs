using System.Collections.Generic;

namespace UApp.Client.Providers
{
    public interface IItemProvider
    {
        /// <summary>
        /// Является ли даный материал хранимым на складе
        /// </summary>
        /// <param name="materialId"></param>
        /// <returns></returns>
        bool IsStockable(string materialId);

        /// <summary>
        /// Отображается ли данный материал при просмотре склада в общем виде
        /// Визуально отображается ли материал на складе?
        /// </summary>
        bool IsViewInStock(string materialId);

        /// <summary>
        /// Можно ли продать данный материал
        /// </summary>
        /// <param name="materialId"></param>
        /// <returns></returns>
        bool IsSellable(string materialId);

        /// <summary>
        /// Получить цену продажи материала
        /// </summary>
        /// <param name="materialId"></param>
        /// <returns></returns>
        KeyValuePair<string, float> GetSellPrice(string materialId);

        /// <summary>
        /// Можно ли покупать данный материал
        /// </summary>
        /// <param name="materialId"></param>
        /// <returns></returns>
        bool IsBuyable(string materialId);

        /// <summary>
        /// Получить цену покупки одного материала
        /// </summary>
        /// <param name="materialId"></param>
        /// <returns></returns>
        KeyValuePair<string, float> GetBuyPrice(string materialId);

        /// <summary>
        /// Получить название материала
        /// </summary>
        /// <param name="materialID"></param>
        /// <returns></returns>
        string GetTitle(string materialID);

        string GetDescription(string materialID);
    }
}
