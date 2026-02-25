using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UApp.Client.Services;
using UApp.Client.Signals;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.DataModels.Signals;
using UApp.Core.Locits;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Behaviors;
using UApp.Core.UI.Windows.Controllers;
using UniRx;
using UnityEngine;
using Utility.Extensions;
using Zenject;

namespace UApp.Client.Managers
{
    /// <summary>
    /// Менеджер синхронизации начнет работать сразу после того, как инициализируются все приватные и публичные модели 
    /// и пользователь уже будет заавторизирован на бэкенде. На этапе инициализации менеджер синхронизирует данные с бэкендом, 
    /// то есть делает pull запрос. Также менеджер подписывается на сигналы <see cref="PushDataSignal"/> и <see cref="PullDataSignal"/> 
    /// для Push и Pull запросов соответственно.
    /// </summary>
    public class SyncManagerLocal : BaseAsyncBootable, ISyncManager, ITickable//, IDisposable
    {
        private readonly IRuntimeModelProvider _privateModelProvider;
        private readonly IPublicModelProvider _publicModelProvider;
        private readonly DiContainer _diContainer;
        private readonly IMainConfig _mainConfig;
        private readonly ILockitsManager _lockitsManager;
        private readonly IAuthenticationManager _authManger;
        private ISyncService _syncService;
        public override float LoadingWeight => 100;

        private List<string> pushedData = new List<string>();
        private bool _waitingPush = false;
        private int _frames = 0;

        private float _lastPushTime = 0; //realtime since startup

        private bool _gameStarted;
        private int _pushDelayFramecount;

        protected override List<Type> Dependencies => new List<Type> {
            typeof(IRuntimeModelProvider),
            typeof(IPublicModelProvider),
            typeof(IAuthenticationManager)
        };

        public SyncManagerLocal(
            DiContainer diContainer,
            IMainConfig mainConfig,
            IRuntimeModelProvider privateDataProvider,
            IPublicModelProvider publicModelProvider,
            IAuthenticationManager authManager,
            ILockitsManager lockitsManager
            ) : base()
        {
            _diContainer = diContainer;
            _mainConfig = mainConfig;
            _lockitsManager = lockitsManager;
            _privateModelProvider = privateDataProvider;
            _publicModelProvider = publicModelProvider;
            _authManger = authManager;

            MessageBroker.Default.Receive<DeleteProfileSignal>().Subscribe(OnDeleteProfile).AddTo(disposables);
        }

        public override async UniTask InitializeAsync()
        {
            _syncService = _diContainer.Instantiate<LocalSyncService>();
            await SyncTime();

#if UNITY_EDITOR
            if (_mainConfig.DebugOptions.PullDataOnInit)
#endif
                await PullData();

            await PushData();

            MessageBroker.Default.Receive<GameStartedSignal>().Subscribe(OnGameStarted).AddTo(disposables);
            MessageBroker.Default.Receive<PushDataSignal>().Subscribe(OnPushData).AddTo(disposables);
            MessageBroker.Default.Receive<PullDataSignal>().Subscribe(OnPullData).AddTo(disposables);
            MessageBroker.Default.Receive<OnApplicationQuitSignal>().Subscribe(OnApplicationQuit).AddTo(disposables);
            MessageBroker.Default.Receive<OnApplicationFocusSignal>().Subscribe(OnApplicationFocus).AddTo(disposables);
            MessageBroker.Default.Receive<OnApplicationPauseSignal>().Subscribe(OnApplicationPause).AddTo(disposables);
            _pushDelayFramecount = 120;
        }

        private void OnGameStarted(GameStartedSignal signal)
        {
            _gameStarted = true;
        }

        private async UniTask PushData(List<string> filter = null)
        {
#if UNITY_EDITOR 
            if (_mainConfig.DebugOptions.PreventPushData)
                return;
#endif
            try
            {
                var data = _privateModelProvider.GetAllDataToPush();
                if (data.Count == 0)
                    return;
                Log("Pushing data...");
                var response = await _syncService.PushAsync(data.ToDictionary(k => k.Key, v => (object)v.Value));

                _privateModelProvider.ChangesPushed(data.ToDictionary(k => k.Key, v => v.Value.Select(x => x.Key).ToList()));
                MessageBroker.Default.Publish(new PushDataSuccessSignal());
                //signalBus.Fire(new UpdateServerTimeSignal { Time = response.SyncAt });
                _lastPushTime = Time.realtimeSinceStartup;
            }
            catch (Exception error)
            {
                LogError($"Fail push data {Environment.NewLine}{error.Message} {Environment.NewLine}StackTrace: {error.StackTrace}");
                await StopAppByError();
            }
        }

        public async UniTask StopAppByError()
        {
            MessageBroker.Default.Publish(new OpenWindowSignal(MessageWindowController.PrefabName)
            {
                CustomParams = new MessageWindowController.Params
                {
                    WindowBehaviourType = typeof(PopUpWindowBehaviour),
                    TitleKey = "critical_error",
                    SubtitleKey = "data_sync_fail",
                    MessageKey = "restart_app",
                    RedButtonTextKey = "quit",
                    OnRedButtonClick = Application.Quit
                }
            });
            await UniTask.WaitWhile(() => true);
        }

        private async UniTask PullData()
        {
            try
            {
                if (!_authManger.IsNewUser)
                {
                    ISyncPullResponse response = await _syncService.PullAsync();
                    await _privateModelProvider.MergeDataFromPull(response.PrivateData);
                }
                MessageBroker.Default.Publish(new PushDataSuccessSignal());
            }
            catch (Exception error)
            {
                LogError($"Pull data fail with: {error} StackTrace: {error.StackTrace}");
                await StopAppByError();
            }
        }

        /// <summary>
        /// Колбэк на сигнал PushDataSignal. Тело метода вынесено в отдельный метод, чтобы его можно было использовать отдельно от сигнала.
        /// </summary>
        /// 
        private void OnPushData(PushDataSignal obj)
        {
            if (_mainConfig.DebugOptions.ExtendedLogHTTP)
            {
                Log("Register next push.");
            }
            if (obj.Filter != null)
            {
                obj.Filter.ForEach(x =>
                {
                    if (pushedData.IndexOf(x) != -1)
                    {
                        pushedData.Add(x);
                    }
                });
            }
            else
            {
                pushedData.Clear();
            }

            if (!_waitingPush)
            {
                    Log("Start delay push counter.");
                _frames = 0;
                _waitingPush = true;
            }
        }

        public void Tick()
        {
            _frames++;
            if (_waitingPush && _frames >= _pushDelayFramecount)
            {
                if (_mainConfig.DebugOptions.ExtendedLogHTTP)
                {
                    Log("Call delay push");
                }
                _frames = 0;
                _waitingPush = false;
                DelayPushData();
            }
        }

        /// <summary>
        /// Пушим данные с задержкой
        /// Вызов этого метода запустит пуш через сек.
        /// Если вызвать несколько раз с интервалом меньше секунды то сделаем пуш 1 раз
        /// </summary>
        /// <param name="filter"></param>
        private async void DelayPushData()
        {
            if (pushedData.Count > 0)
            {
                await PushData(pushedData);
            }
            else
            {
                await PushData();
            }
        }

        /// <summary>
        /// Колбэк на сигнал PullDataSignal. Тело метода вынесено в отдельный метод, чтобы его можно было использовать отдельно от сигнала.
        /// </summary>
        private async void OnPullData(PullDataSignal obj)
        {
            if (_mainConfig.DebugOptions.PullDataOnSignal)
                await PullData();
        }

        /// <summary>
        /// Делаем пуш на сервер когда снимаем с паузы.
        /// </summary>
        private void OnApplicationPause(OnApplicationPauseSignal signal)
        {
            if (signal.IsPause)
            {
                PushData().WrapErrors();
            }
            else
            { 
                SyncTime().WrapErrors();
            }
        }

        /// <summary>
        /// Делаем пуш на сервер когда снимаем с паузы.
        /// </summary>
        private void OnApplicationFocus(OnApplicationFocusSignal signal)
        {
            if (!signal.IsFocus)
            {
                PushData().WrapErrors();
            }
            else
            {
                SyncTime().WrapErrors();
            }
        }

        /// <summary>
        /// Делаем пуш на сервер когда виходимо з гри.
        /// </summary>
        private void OnApplicationQuit(OnApplicationQuitSignal signal)
        {
            PushData().WrapErrors();
        }

        private async void OnDeleteProfile(DeleteProfileSignal signal)
        {
            var response = await _syncService.DeleteProfile(_authManger.UserID);
            if (response.Value)
                Dispose();
            signal.Result?.Invoke(response.Value);
        }

        private async UniTask SyncTime()
        {
            //отсылаем сигнал, что серверное время обновилось. Сигнал ловит TimeManager 
            //и обновляет у себя время
            var response = await _syncService.SyncTime();
            //signalBus.Fire(new UpdateServerTimeSignal { Time = response.serverTime });       
        }

        public UniTask PullPublicData()
        {
            return UniTask.NextFrame();
        }
    }
}