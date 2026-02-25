using CodeStage.AntiCheat.Storage;
using Cysharp.Threading.Tasks;
using UApp.Client.Configs;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.DataModels.Parsers;
using UApp.Core.Locits;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace UApp.Client.Services
{
    /// <summary>
    /// Осуществляет синхронизацию данных игрока. 
    /// </summary>
    public class LocalSyncService : ISyncService
    {
        private readonly IWrappedLogger _logger;
        private readonly IMainConfig _mainConfig;
        private readonly ITimeManager _timeManager;

        public LocalSyncService(IWrappedLogger logger, IMainConfig mainConfig, ITimeManager timeManager)
        {
            _logger = logger;
            _mainConfig = mainConfig;
            _timeManager = timeManager;
        }
        /// <summary>
        /// Отсылет Push запрос на бэкенд - на сервер уходят все измененные данные
        /// </summary>
        public void Push(Dictionary<string, object> data)
        {
            throw new NotImplementedException();
        }
        public async UniTask<ISyncPushResponse> PushAsync(Dictionary<string, object> data)
        {
            await BinaryParser.SerializeAsync(data, _mainConfig.PrivateDataPath, "UserPrivateData", true);

            var response = new SyncPushResponseMock(_timeManager.CurrentTime);

            ObscuredPrefs.SetLong("SyncAt", response.syncAt);
            ObscuredPrefs.Save();
            Log("Push success. Timestamp: " + response.syncAt);
            return response;
        }

        /// <summary>
        /// Отсылет Pull запрос на бэкенд. В ответ приходят измененные публичные и приватные данные от бэкенда
        /// </summary>
        public void PullRequest()
        {
            throw new NotImplementedException();
        }
        public async UniTask<ISyncPullResponse> PullAsync()
        {
            var time = ObscuredPrefs.GetLong("SyncAt");
            if (_mainConfig.DebugOptions.ExtendedLogHTTP)
            {
                Log("Pull timestamp: " + time);
            }

            var response = new SyncPullResponseMock(await BinaryParser.DeserializeAsync(_mainConfig.PrivateDataPath, "UserPrivateData"));

            return response;
        }

        /// <summary>
        /// Отсылет Copy запрос на бэкенд для поиска и копирования прогресса
        /// </summary>
        /// <param name="ids">Словарь идентификаторов социальных сетей</param>
        /// <returns></returns>
        public UniTask<IProgressResponse> FindProgressAsync(Dictionary<string, object> ids)
        {
            throw new NotImplementedException();
        }

        public UniTask<Dictionary<string, object>> PullPrivateModelAsync(string dataName)
        {
            throw new NotImplementedException();
        }

        public async UniTask<IBooleanResponse> DeleteProfile(int userId)
        {
            await UniTask.Delay(10);
            return new BooleanResponseMock(true);
        }

        public async UniTask<IGetTimeResponse> SyncTime()
        {
            await UniTask.Delay(10);
            return new GetTimeResponseMock();
        }
        protected void Log(string message)
        {
            _logger.Log("SyncServiceLocal", message, LogLevel.Info, "yellow");
        }
        protected void LogError(string message)
        {
            _logger.Log("SyncServiceLocal", message, LogLevel.Error, "purple");
        }

        private class SyncPushResponseMock : ISyncPushResponse
        {
            public readonly long syncAt;
            public Dictionary<string, List<string>> Data => throw new NotImplementedException();

            public SyncPushResponseMock(long currentTime)
            {
                syncAt = currentTime;
            }

        }
        private class SyncPullResponseMock : ISyncPullResponse
        {
            public Dictionary<string, object> PrivateData { get; private set; }
            public SyncPullResponseMock(Dictionary<string, object> dictionary)
            {
                PrivateData = dictionary;
            }
        }
        private class BooleanResponseMock : IBooleanResponse
        {
            public bool Value { get; private set; }
            public BooleanResponseMock(bool value)
            {
                Value = value;
            }

        }
        private class GetTimeResponseMock : IGetTimeResponse
        {
            public DateTime Time { get; private set; }
            public GetTimeResponseMock()
            {
                Time = DateTime.Now;
            }

            public int serverTime { get; }
        }
        [Serializable]
        private class MetaData
        {
            public int updateTime;
        }
    }
}