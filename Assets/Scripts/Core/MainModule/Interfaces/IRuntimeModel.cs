using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace UApp.Core.Main.Interfaces
{
    public interface IRuntimeModel
    {
        /// <summary>
        /// Под этим именем сохраняем документ на в базу данных
        /// </summary>
        string DataName { get; }

        /// <summary>
        /// Инициализировать документ
        /// </summary>
        void Initialize();
        bool IsInitialized();

        /// <summary>
        /// Обновить свойства в документе на новые
        /// </summary>
        /// <param name="inData">Новые свойства</param>
        UniTask Merge(Dictionary<string, object> inData);

        /// <summary>
        /// Получить свойства которые изменились
        /// </summary>
        /// <returns>Данные которые изменились</returns>
        Dictionary<string, object> GetChanges();

        /// <summary>
        /// Get all data
        /// </summary>
        /// <returns></returns>
        Dictionary<string, object> Serialize();

        /// <summary>
        /// Запоминаем какие свойства отправились на сервер
        /// </summary>
        /// <param name="properties">Ключи свойств</param>
        void ChangesPushed(List<string> properties);

        /// <summary>
        /// Делает первоначальную инициализацию модели, наполняет ее дефолтными данными.
        /// </summary>
        void Setup();
    }
}