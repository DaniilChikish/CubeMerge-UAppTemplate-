using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using Utility.Extensions.Json;
using Zenject;

namespace UApp.Core.DataModels
{
    public abstract class BaseRuntimeModelProvider : BaseAsyncBootable, IRuntimeModelProvider
    {
        private readonly DiContainer _diContainer;
        private List<IRuntimeModel> _dataModels;

        public BaseRuntimeModelProvider(DiContainer diContainer) : base()
        {
            _diContainer = diContainer;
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
            _dataModels = _diContainer.ResolveAll<IRuntimeModel>();
            if (IsNewUser())
            {
                SetupAll();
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

        private void InitAll()
        {
            foreach (var m in _dataModels)
            {
                InitModel(m);
            }
        }

        /// <summary>
        /// Wrapped method for <see cref="IRuntimeModel.Initialize"/>
        /// </summary>

        /// <param name="dataModel"></param>
        private void InitModel(IRuntimeModel dataModel)
        {
            try
            {
                dataModel.Initialize();
            }
            catch (Exception e)
            {
                LogError($"Initializing model {dataModel.DataName} fail. {e.Message} \n {e.StackTrace}");
            }
        }

        public T Get<T>() where T : class, IRuntimeModel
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
        public void Set<T>(T item) where T : class, IRuntimeModel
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

        public Dictionary<string, Dictionary<string, object>> GetAllDataToPush()
        {
            var result = new Dictionary<string, Dictionary<string, object>>();
            foreach (var dataModel in _dataModels)
            {
                var chahges = dataModel.Serialize();
                if (chahges == null || chahges.Count == 0)
                    continue;
                result.Add(dataModel.DataName, chahges);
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
            InitAll();
            if (data != null)
            {
                foreach (var item in data)
                {
                    var index = _dataModels.FindIndex(x => x.DataName == item.Key);
                    if (index != -1)
                    {
                        try
                        {
                            if (item.Value is string str)
                            {
                                JObject jsonObject = JObject.Parse(str);
                                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                                foreach (JProperty property in jsonObject.Properties())
                                {
                                    dictionary.Add(property.Name, property.Value.ToString());
                                }
                                await _dataModels[index].Merge(dictionary);
                            }

                            else
                                await _dataModels[index].Merge(item.Value.ToObject<Dictionary<string, object>>());
                        }
                        catch (Exception error)
                        {
                            throw new Exception(
                                $"Merge model {item.Key} fail with: {error} StackTrace: {error.StackTrace}");
                        }
                    }
                }
            }
        }
    }
}