using Cysharp.Threading.Tasks;

namespace UApp.Core.Main.Interfaces
{
    public interface IPublicModel
    {
        /// <summary>
        /// Имя файла
        /// </summary>
        string DataName { get; }

        /// <summary>
        /// Папка с файлом
        /// </summary>
        string Folder { get; }
        bool ContainsInBuild { get; }
        bool ContainsInCMS { get; }

        /// <summary>
        /// Инициализация контейнеров и чтение данных имеющихся на диске в PersistentData и StreamingAssets
        /// </summary>
        /// <param name="mainConfig"></param>
        /// <param name="superdata"></param>
        /// <returns></returns>
        UniTask ReadAsync(IMainConfig mainConfig, IAssetService assetService);
        /// <summary>
        /// Заполнение контейнера обновленными данными из супердаты и запись на диск
        /// </summary>
        /// <param name="mainConfig"></param>
        /// <param name="superdata">Структура данных с админ панели, пришедшая с бэкенда</param>
        void Merge(IMainConfig mainConfig, ISuperPublicScheme superdata);
        /// <summary>
        /// Заполнение контейнера обновленными данными из супердаты и запись на диск
        /// </summary>
        /// <param name="mainConfig"></param>
        /// <param name="superdata">Сериализованые данные, пришедшая с бэкенда</param>
        void Parse(IMainConfig mainConfig, string superdata);
    }
}