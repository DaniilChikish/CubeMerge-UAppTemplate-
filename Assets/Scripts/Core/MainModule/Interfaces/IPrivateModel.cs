using Cysharp.Threading.Tasks;
using System.Collections.Generic;
namespace UApp.Core.Main.Interfaces
{
    public interface IPrivateModel
    {
        /// <summary>
        /// Под этим именем сохраняем документ на в базу данных
        /// </summary>
        string DataName { get; }

        bool SaveLock { get; set; }
        int Tick { get; set; }

        /// <summary>
        /// Прочитать документ с диска
        /// </summary>
        UniTask<bool> ReadAsync();

        /// <summary>
        /// Запись данных на диск
        /// </summary>
        /// <param name="push">Вызов сигнала на пуш сразу после сохранения</param>
        /// <returns></returns>
        UniTask SaveAsync(bool push = true);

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
        /// Запоминаем какие свойства отправились на сервер
        /// </summary>
        /// <param name="properties">Ключи свойств</param>
        void ChangesPushed(List<string> properties);

        /// <summary>
        /// Делает первоначальную инициализацию модели, наполняет ее дефолтными данными.
        /// </summary>
        void Setup();


        void DelaySave();
    }
}