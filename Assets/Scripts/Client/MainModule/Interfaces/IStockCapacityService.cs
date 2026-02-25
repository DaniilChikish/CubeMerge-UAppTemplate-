using UApp.Core.Main.Interfaces;
using System.Collections.Generic;

namespace UApp.Client.Services
{
    /// <summary>
    /// Сервис отвечает за определение обьема склада
    /// </summary>
    public interface IStockCapacityService : IAsyncBootable
    {        
        /// <summary>
        /// Возвращает максимальное количество определенного материала на складе на текущем уровне.
        /// int.MaxValue если ограничения нет.
        /// </summary>
        /// <param name="materialId"></param>
        /// <returns></returns>
        int GetStockMaterialCapacity(string materialId);

        /// <summary>
        /// Возвращает максимальный обьем склада на текущем уровне.
        /// int.MaxValue если ограничения нет.
        /// </summary>
        /// <returns></returns>
        int GetStockVolume();

        /// <summary>
        /// Возвращает текущий заполненный обьем склада.
        /// </summary>
        /// <returns></returns>
        int GetStockFill();
        bool HasSpace(string materialId, int count);
        bool HasSpace(IEnumerable<KeyValuePair<string, int>> pairs);
    }
}
