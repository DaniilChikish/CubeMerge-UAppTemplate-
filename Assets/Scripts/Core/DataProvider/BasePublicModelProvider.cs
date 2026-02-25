using Cysharp.Threading.Tasks;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace UApp.Core.Providers
{
    /// <summary>
    /// Хранит все игровые данные, вызывает загрузку и предоставляет доступ к ним
    /// </summary>
    public abstract class BasePublicModelProvider : BaseAsyncBootable, IPublicModelProvider
    {
        private readonly DiContainer _diContainer;
        private readonly IMainConfig _mainConfig;
        private readonly IAssetService _assetService;

        private List<IPublicModel> _dataModels;
        public BasePublicModelProvider(DiContainer diContainer, IMainConfig mainConfig, IAssetService assetService) : base()
        {
            _diContainer = diContainer;
            _mainConfig = mainConfig;
            _assetService = assetService;
        }
        public override float LoadingWeight => 280;
        public override float GetLoadingProgress() => 0;

        /// <summary>
        /// Получение всех моделей по интерфейсу, вызов процесса чтения в них.
        /// Последовательно
        /// </summary>
        /// <returns></returns>
        public override async UniTask InitializeAsync()
        {
            _dataModels = _diContainer.ResolveAll<IPublicModel>();

            var tasks = new List<UniTask>();
            foreach (var dataModel in _dataModels)
            {
                tasks.Add(ReadModelAsync(dataModel));
            }

            await UniTask.WhenAll(tasks);
        }

        private async UniTask ReadModelAsync(IPublicModel dataModel)
        {
            try
            {
                await dataModel.ReadAsync(_mainConfig, _assetService);
            }
            catch (Exception e)
            {
                LogError("Initializing model fail: " + e.Message);
            }
        }


        /// <summary>
        /// Вызов обновления всех данных после получения обновления с сервера
        /// </summary>
        /// <param name="superdata">Обновленные данные с сервера</param>
        public void ParseDataFromPull(Dictionary<string, object> superdata)
        {
            foreach (var dataModel in _dataModels)
            {
                if (superdata.ContainsKey(dataModel.DataName))
                {
                    dataModel.Parse(_mainConfig, superdata[dataModel.DataName].ToString());
                }
            }
        }

        public void MergeDataFromPull(ISuperPublicScheme superdata)
        {
            foreach (var dataModel in _dataModels)
            {
                if (dataModel.ContainsInCMS)
                {
                    try
                    {
                        dataModel.Merge(_mainConfig, superdata);
                    }
                    catch (Exception error)
                    {
                        logger.LogException(error);
                    }
                }
            }
        }

        /// <summary>
        /// Получение данных по типу
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Get<T>() where T : class, IPublicModel
        {
            return _dataModels.Find(x => x is T) as T;
        }

        /// <summary>
        /// Получить модель данных по ключу, он же DataName
        /// </summary>
        /// <param name="key">DataName</param>
        /// <returns></returns>
        public IPublicModel Get(string key)
        {
            return _dataModels.Find(x => x.DataName == key);
        }

        public DateTime GetLastUpdateTime()
        {
            DateTime output;
            if (DateTime.TryParse(PlayerPrefs.GetString("GameDataUpdateProvider_LastUpdateTime", string.Empty), out output))
                return output;
            else return new DateTime();
        }

        private void SetLastUpdateTime()
        {
            PlayerPrefs.SetString("GameDataUpdateProvider_LastUpdateTime", DateTime.UtcNow.ToString());
        }
    }
}
