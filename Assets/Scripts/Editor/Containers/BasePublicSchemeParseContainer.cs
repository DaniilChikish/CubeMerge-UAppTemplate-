using UApp.Core.DataModels.Public.Schemes;
using UApp.Core.Main;
using Newtonsoft.Json;
using System.IO;
using UnityEngine;

namespace UApp.Editor.Containers
{
    internal abstract class BasePublicSchemeParseContainer<TContainer> : ScriptableObject where TContainer : class, IPublicScheme, new ()
    {
        public string DataName => this.name;

        /// <summary>
        /// Если модель сохраняет на диск больше одного файла опционально можно указать папку
        ///     что бы в ней групировать файлы
        /// </summary>
        public virtual string Folder { get; } = string.Empty;

        protected abstract void WriteToAdrressables();
        protected void SerializeContainer(TContainer container)
        {
            var path = $"Assets/AddressableAssets/{EngineConstants.AdressableGameDataFolder}/{Folder}{DataName}.json";
            var jsonData = JsonConvert.SerializeObject(container);
            File.WriteAllText(path, jsonData);
            Debug.Log("Saved to " + path);
        }
    }
}
