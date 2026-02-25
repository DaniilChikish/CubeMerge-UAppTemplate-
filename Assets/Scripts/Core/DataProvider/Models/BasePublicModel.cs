using Cysharp.Threading.Tasks;
using UApp.Core.DataModels.Parsers;
using UApp.Core.DataModels.Public.Schemes;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;
using Utility.Extensions;

namespace UApp.Core.DataModels.Public
{
    /// <summary>
    /// Выполняет загрузку игровых данных.
    /// Читает данные из бинарных файлов в PersistentData. 
    /// Если бинарных файлов нет, читает из StreamingAssets
    /// Обновляет и перезаписывает данные когда они передаются от GameDataProvider внутри GameDataStruct. 
    /// Требует реализовать метод Unpack для получения соответсвующей структуры с данными из поля в GameDataStruct.
    /// Содежит виртуальный метод PostRead который вызывается после каждого чтения и обновления данных, на случай неоходимости их постобработки в потомках. 
    /// Например для преобразования простых типов в более сложные структуры для их последующего использования.
    /// </summary>
    /// <typeparam name="T">Определяет структуры хранимых данных</typeparam>
    public abstract class BasePublicModel<T> : IPublicModel where T : IPublicScheme
    {
        /// <summary>
        /// Сохраняемые данные
        /// </summary>
        public T Content { get; private set; }

        public abstract string DataName { get; }

        /// <summary>
        /// Если модель сохраняет на диск больше одного файла опционально можно указать папку
        ///     что бы в ней групировать файлы
        /// </summary>
        public virtual string Folder { get; } = string.Empty;

        /// <summary>
        /// Дефолтні дані йдуть в білді (StreamingAssets)
        /// </summary>
        public virtual bool ContainsInBuild { get; } = true;
        public virtual bool ContainsInCMS { get; } = true;

        /// <summary>
        /// Дані кешуються в бінарниках в PublicDataPersistentPath
        /// </summary>
        public virtual bool Cashing { get; } = true;

        /// <summary>
        /// Чтение данных с диска
        /// </summary>
        /// <param name="mainConfig"></param>
        /// <param name="assetService">Cервис из которого читаем дефолтные данные</param>
        /// <returns></returns>
        public async UniTask ReadAsync(IMainConfig mainConfig, IAssetService assetService)
        {
            if ((!Cashing || !await ReadBinaryAsync(mainConfig)) && ContainsInBuild)
            {
               await ReadAddressables(mainConfig, assetService);
            }
        }      

        /// <summary>
        /// Обновление данных
        /// </summary>
        /// <param name="mainConfig"></param>
        /// <param name="superdata">Обновленные данные</param>
        public void Merge(IMainConfig mainConfig, ISuperPublicScheme superdata)
        {
            var data = Unpack(superdata);
            if (data != null)
            {
                Update(mainConfig, data);
            }
        }
        
        /// <summary>
        /// Обновление данных
        /// </summary>
        /// <param name="mainConfig"></param>
        /// <param name="superdata">Сериализованые данные</param>
        public void Parse(IMainConfig mainConfig, string superdata)
        {
            if (superdata != null)
            {
                Update(mainConfig, Parse(superdata));
            }
        }

        /// <summary>
        /// Получение данных из нужного поля супердаты
        /// </summary>
        /// <param name="superdata">Передается от дата провайдера, содержит поля со всеми данными</param>
        /// <returns></returns>
        protected virtual T Unpack(ISuperPublicScheme superdata)
        {
            return superdata.GetScheme<T>(DataName);
        }
        /// <summary>
        /// Чтение данных с диска
        /// </summary>
        /// <param name="mainConfig"></param>
        /// <returns></returns>
        public async UniTask<bool> ReadBinaryAsync(IMainConfig mainConfig)
        {
            if (!BinaryParser.FileExists(Path.Combine(mainConfig.PublicDataPersistentPath, Folder), DataName))
                return false;
            
            T data = default;
            try
            {
                data = await BinaryParser.DeserializeAsync<T>(Path.Combine(mainConfig.PublicDataPersistentPath, Folder), DataName);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Public data - {DataName}: Read binary fail with exception - {e.Message}");
            }

            if (data == null)
            {
                return false;
            }

            Content = data;
            return true;
        }

        /// <summary>
        /// Чтение данных из билда на случай отсутствия их в PersistentData
        /// </summary>
        public async UniTask ReadAddressables(IMainConfig mainConfig, IAssetService assetService)
        {
            try
            {
                var textAsset =
                    await assetService.GetAssetAsync<TextAsset>($"GameData/{Folder}{DataName}.json", GetType());

                Content = Parse(textAsset.text);
            }
            catch (Exception e)
            {
                throw new Exception($"Fail read gamedata {DataName}. {e.Message}");
            }
        }

        /// <summary>
        /// Замена данных полученных с обновлением в контейнере и запись на диск
        /// </summary>
        /// <param name="mainConfig"></param>
        /// <param name="data"></param>
        public void Update(IMainConfig mainConfig, T data)
        {
            Content = data;
            if (Cashing)
            {
                WriteAsync(mainConfig).WrapErrors();
            }
        }

        private async UniTask WriteAsync(IMainConfig mainConfig)
        {
            await BinaryParser.SerializeAsync(Content, Path.Combine(mainConfig.PublicDataPersistentPath, Folder), DataName);
#if UNITY_EDITOR
            WriteToAdrressables(false);
#endif
        }

        private T Parse(string jsonData)
        {
            return JsonConvert.DeserializeObject<T>(jsonData);
        }

#if UNITY_EDITOR
        public void CreateEmpty()
        {
            Content = Activator.CreateInstance<T>();
        }
        public void Update(IMainConfig mainConfig, T data, bool forceWrite)
        {
            Content = data;
            BinaryParser.SerializeAsync(Content, Path.Combine(mainConfig.PublicDataPersistentPath, Folder), DataName).WrapErrors();
            WriteToAdrressables(forceWrite);
        }
        public void Update(IMainConfig mainConfig, bool forceWrite)
        {
            BinaryParser.SerializeAsync(Content, Path.Combine(mainConfig.PublicDataPersistentPath, Folder), DataName).WrapErrors();
            WriteToAdrressables(forceWrite);
        }

        private void WriteToAdrressables(bool forceWrite)
        {
            if (Content != null && (forceWrite || ContainsInBuild))
            {
                var path = $"{EngineConstants.AdressableAssetPath}/{EngineConstants.AdressableGameDataFolder}/{Folder}{DataName}.json";
                var jsonData = JsonConvert.SerializeObject(Content);
                File.WriteAllText(path, jsonData);
                Debug.Log("Saved to " + path);
            }
        }
#endif
    }
}