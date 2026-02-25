using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using Utility.Extensions.Json;
using Zenject;

namespace UApp.Core.DataModels
{
    public abstract class BasePrivateModelProvider : BaseAsyncBootable, IPrivateModelProvider
    {
        private readonly DiContainer _diContainer;
        private List<IPrivateModel> _dataModels;
        private ISyncService _syncService;

        public BasePrivateModelProvider(DiContainer diContainer, ISyncService syncService) : base()
        {
            _diContainer = diContainer;
            _syncService = syncService;
        }
        public override float LoadingWeight => 140;
        public override float GetLoadingProgress() => 0;

        /// <summary>
        /// Получение всех моделей по интерфейсу, вызов процесса чтения/обновления в них.
        /// Последовательно
        /// </summary>
        /// <returns></returns>
        public override async UniTask InitializeAsync()
        {
            _dataModels = _diContainer.ResolveAll<IPrivateModel>();
            if (IsNewUser())
            {
                SetupAll();
            }
            else
            {
                await ReadAll();
            }
        }

        protected abstract bool IsNewUser();

        /// <summary>
        /// Делаем первоначальное наполнение моделей.
        /// </summary>
        private void SetupAll()
        {
            foreach (var dataModel in _dataModels)
            {
                dataModel.Setup();
            }
        }

        /// <summary>
        /// Считываем все модели из сохранения на девайсе или запрашиваем с сервера
        /// </summary>
        /// <returns></returns>
        private async Task ReadAll()
        {
            await Task.WhenAll(_dataModels.Select(ReadModelAsync));
        }

        private async Task ReadModelAsync(IPrivateModel dataModel)
        {
            try
            {
                if (!await dataModel.ReadAsync())
                {
                    LogWarning($"Direct pull {dataModel.DataName}");
                    var responce = await _syncService.PullPrivateModelAsync(dataModel.DataName);
                    if (responce != null && responce.Count > 0) //На сервере нет этой модели
                        await dataModel.Merge(responce);
                    else
                        dataModel.Setup();
                }
            }
            catch (Exception e)
            {
                LogError($"Initializing model {dataModel.DataName} fail. {e.Message} \n {e.StackTrace}");
            }
        }

        public T Get<T>() where T : class, IPrivateModel
        {
            return _dataModels.Find(x => x is T) as T;
        }

        public List<T> GetAll<T>() where T : class
        {
            return _dataModels.Where(x => x is T).OfType<T>().ToList();
        }
        
        /// <summary>
        /// Добавляет или заменяет имеющуюся модель новой.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        public void Set<T>(T item) where T : class, IPrivateModel
        {
            var index = _dataModels.FindIndex(x => x is T);
            if (index == -1)
                _dataModels.Add(item);
            else
                _dataModels[index] = item;
        }

        public Dictionary<string, Dictionary<string, object>> GetChangedDataToPush(List<string> filter = null)
        {
            var result = new Dictionary<string, Dictionary<string, object>>();
            foreach (var dataModel in _dataModels)
            {
                var chahges = dataModel.GetChanges();
                if (chahges == null || chahges.Count == 0)
                    continue;

                if (filter == null || filter.Count == 0 || filter.Contains(dataModel.DataName))
                {
                    result.Add(dataModel.DataName, chahges);
                }

                
            }

            return result;
        }

        public void ChangesPushed(Dictionary<string, List<string>> data)
        {
            foreach (var dataModel in _dataModels.Where(m => data.ContainsKey(m.DataName)))
            {
                dataModel.ChangesPushed(data[dataModel.DataName]);
            }
        }

        /// <summary>
        /// Синхронизируем данные, которые пришли с бэкенда с приватными моделями
        /// </summary>
        /// <param name="data">Данные с бэкенда, словарь данных моделей</param>
        public async UniTask MergeDataFromPull(Dictionary<string, object> data)
        {
            if (data != null)
            {
                foreach (var item in data)
                {
                    var index = _dataModels.FindIndex(x => x.DataName == item.Key);
                    if (index != -1)
                    {
                        await _dataModels[index].Merge(item.Value.ToObject<Dictionary<string, object>>());
                    }
                }
            }
        }
    }
}