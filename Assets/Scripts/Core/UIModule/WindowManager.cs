using Cysharp.Threading.Tasks;
using UApp.Core.Locits;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UApp.Core.UI.HUD;
using UApp.Core.UI.Interfaces;
using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Behaviors;
using UApp.Core.UI.Windows.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utility;
using Utility.Extensions;
using Zenject;
using Object = UnityEngine.Object;

namespace UApp.Core.UI.Windows
{
    public class WindowManager : BaseAsyncBootable, IWindowManager, IDisposable, ITickable
    {
        private readonly DiContainer _diContainer;
        private readonly IAssetService _assetService;
        private readonly IGameManager _gameManager;

        protected WindowManagerModel _model;
    
        private Canvas _gui;
        private Image _faderTemplate;   
        private bool _openingInProcess;
        private readonly List<Image> _faderPool = new List<Image>();
        private HudGroup _baseHudGroup;

        public Canvas GUI => _gui;
        public WindowManagerModel Model => _model;

        protected override List<Type> Dependencies => new List<Type> { typeof(ILockitsManager) };
        public override float LoadingWeight => 500;

        protected WindowManager(DiContainer diContainer, IAssetService assetService, IGameManager gameManager) : base()
        {
            _diContainer = diContainer;
            _assetService = assetService;
            _gameManager = gameManager;


            MessageBroker.Default.Receive<OpenWindowSignal>().Subscribe(OnOpenWindow).AddTo(disposables);
            MessageBroker.Default.Receive<CloseWindowSignal>().Subscribe(OnCloseWindow).AddTo(disposables);
            MessageBroker.Default.Receive<CloseAllWindowsSignal>().Subscribe(OnCloseAllWindow).AddTo(disposables);
            MessageBroker.Default.Receive<SetBaseHudStateSignal>().Subscribe(OnSetBaseHudStateSignal).AddTo(disposables);
            //signalBus.Subscribe<GameStateChangedSignal>(OnGameStateSignal);
        }

        /// <summary>
        /// Есть ли окрытые окна?
        /// </summary>
        public bool HasOpenWindow()
        {
            return _model.OpenedWindows.Count > 0;
        }
        /// <summary>
        /// Есть ли в очереди окна?
        /// </summary>
        public bool HasWindowInQueue()
        {
            return _model.WindowQueue.Count > 0;
        }

        public bool HasOpenWindowByInterface<T>() where T : class
        {
            return _model.OpenedWindows.Exists(w => InterfaceTypeCheck(w.behaviour.WindowController, typeof(T)));
        }

        private bool InterfaceTypeCheck(IWindowController windowController, Type type)
        {
            return type.IsInstanceOfType(windowController);
        }

        /// <summary>
        /// Получить открытое окно
        /// </summary>
        public IWindowController GetTopWindow()
        {
            if (!HasOpenWindow())
            {
                return null;
            }

            return _model.OpenedWindows.Last().behaviour.WindowController;
        }

        /// <summary>
        /// Получить все открытые окна
        /// </summary>
        public List<IWindowController> GetOpenedWindows()
        {
            if (!HasOpenWindow())
            {
                return null;
            }

            return _model.OpenedWindows.Select(x => x.behaviour.WindowController).ToList();
        }

        public bool IsWindowOpened(string prefabName)
        {
            if (!HasOpenWindow())
            {
                return false;
            }

            return _model.OpenedWindows.Any(w => w.windowName == prefabName);
        }

        public bool IsWindowOpening(string prefabName)
        {
            return _model.WindowQueue.Any(w => w.WindowName == prefabName);
        }

        /// <summary>
        /// получить открытое окно по типу его контроллера
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns>инстанс окна заданного типа</returns>
        public T GetOpenWindow<T>() where T : class, IWindowController
        {
            if (HasOpenWindow() == false)
                return null;
            var result = _model.OpenedWindows.FirstOrDefault(w => w.behaviour.WindowController is T);
            if (result == default)
                return null;

            return (T)result.behaviour.WindowController;
        }

        public IWindowController GetOpenedWindow(string prefabName, bool substring = false)
        {
            if (!HasOpenWindow())
            {
                return null;
            }
            var entry = _model.OpenedWindows.Find(w => substring ? w.windowName.Contains(prefabName) : w.windowName == prefabName);

            if (entry != default)
                return entry.behaviour.WindowController;
            return null;
        }

        /// <summary>
        /// получить открытое окно по интерфейсу его контроллера
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns>инстанс окна реализующего интерфейс типа T</returns>
        public T GetOpenWindowByInterface<T>() where T : class
        {
            if (HasOpenWindow() == false)
                return null;
            var result = _model.OpenedWindows.FirstOrDefault(w => InterfaceTypeCheck(w.behaviour.WindowController, typeof(T)));
            if (result == default)
                return null;
            return result.behaviour.WindowController as T;
        }

        /// <summary>
        /// асинхронно получить открытое окно по интерфейсу его контроллера
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public async UniTask<T> GetOpenWindowByInterfaceAsync<T>() where T : class
        {
            (string windowName, BaseWindowBehaviour behaviour) result = default;
            await UniTask.WaitUntil(() =>
            {
                result = _model.OpenedWindows.FirstOrDefault(w => InterfaceTypeCheck(w.behaviour.WindowController, typeof(T)));
                return result != default;
            });
            return result.behaviour.WindowController as T;
        }

        /// <summary>
        /// асинхронно получить открытое окно по интерфейсу его контроллера, при этом исключая окно, ссылка на которое была передана в параметре
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public async UniTask<T> GetOpenedWindowByInterfaceExcludeAsync<T>(IWindowController exclude) where T : class
        {
            (string windowName, BaseWindowBehaviour behaviour) result = default;
            await UniTask.WaitUntil(() =>
            {
                result = _model.OpenedWindows
                    .FirstOrDefault(w => InterfaceTypeCheck(w.behaviour.WindowController, typeof(T)) && w.behaviour.WindowController != exclude);
                return result != default;
            });
            return result.behaviour.WindowController as T;
        }

        /// <summary>
        /// получить окно из очереди на окрытие, предполагается, что окно точно должно быть открыться
        /// </summary>
        /// <returns></returns>
        public async UniTask<T> GetWindowFromQueueAsync<T>() where T : class, IWindowController
        {
            await UniTask.WaitUntil(() => _model.IsWindowOpening<T>());
            return _model.GetWindowFromQueue<T>().WindowController as T;
        }

        public List<IWindowController> GetAllWindowFromQueue()
        {
            return _model.WindowQueue.Select(w => w.WindowController).ToList();
        }

        protected virtual void CreateModel(DiContainer diContainer, IAssetService assetService)
        {
            _model = new WindowManagerModel(diContainer, assetService);
        }

        private async UniTask SpawnGuiAsync()
        {
            var prefab = await _assetService.GetAssetAsync<GameObject>("Windows/GUI.prefab", GetType());
            _gui = _diContainer.InstantiatePrefabForComponent<Canvas>(prefab);
            _gui.name = "GUI";
            _faderTemplate = _gui.transform.Find("FaderTemplate").GetComponent<Image>();
            _faderTemplate.gameObject.SetActive(false);
        }

        private async void OnCloseWindow(CloseWindowSignal obj)
        {
            if (_model.IsWindowOpening(obj.WindowName))
            {
                var queueItem = _model.WindowQueue.Find(x => x.WindowName == obj.WindowName);
                queueItem.CancelOpening = true;
                MessageBroker.Default.Publish(new WindowClosedSignal(obj.WindowName));
                return;
            }

            var item = _model.GetOpenedWindow(obj.WindowName);
            if (item == null)
            {
                _model.RemoveWindowFromQueue(obj.WindowName);
                return;
            }
            var window = item.WindowController;
            if (window == null)
                return;

            await item.CloseWindowAsync(obj.IsPlayCloseAnimation, obj.ShowHud);
            if (window.ReleaseWindowAfterClose || obj.ReleaseWindowAfterClose)
                _model.ReleaseWindowInstance(obj.WindowName);
            _model.OpenedWindows.Remove((obj.WindowName, item));
            MessageBroker.Default.Publish(new WindowClosedSignal(obj.WindowName));
            TryOpenWindowFromQueueAsync().WrapErrors();
        }

        private void OnCloseAllWindow(CloseAllWindowsSignal signal)
        {
            foreach (var window in _model.WindowInstances.Values)
            {
                if (window == null || signal.CloseInQueue == false && window.State != WindowStatesEnum.Opened)
                    continue;

                window.FireClose();
            }
        }
        private void OnSetBaseHudStateSignal(SetBaseHudStateSignal signal)
        {
            _baseHudGroup = signal.HudState.enabledGroup;
        }
        private void OnOpenWindow(OpenWindowSignal signal)
        {
            if (signal.CustomParams.WindowBehaviourType != null &&
                !signal.CustomParams.WindowBehaviourType.IsSubclassOf(typeof(BaseWindowBehaviour)))
            {
                LogError($"WindowBehaviourType must be subclass of {typeof(BaseWindowBehaviour)}, not a {signal.CustomParams.WindowBehaviourType}");
                return;
            }

            if (_model.AlreadyOpeningOrOpened(signal.WindowName))
            {
                return; //окно уже открываеться либо открыто
            }
            
            AddWindowToQueueAsync(signal);
        }

        private async void AddWindowToQueueAsync(OpenWindowSignal signal)
        {
            _model.AddWindowToQueue(signal);

            if (!_model.WindowInstances.ContainsKey(signal.WindowName))
            {
                if (signal.CustomParams.Parent == null)
                {
                    await _model.InstantiateWindowAsync(signal.WindowName, _gui.transform);
                }
                else
                {
                    await _model.InstantiateWindowAsync(signal.WindowName, signal.CustomParams.Parent);
                }
                //после того как инстантиировали окно вставляем его в елемент в очереди
                _model.SetInstanceToQueueItem(signal.WindowName, signal.CustomParams.WindowBehaviourType);
            }
            else
            {
                if (signal.CustomParams.Parent == null)
                {
                    _model.WindowInstances[signal.WindowName].transform.SetParent(_gui.transform);
                }
                else
                {
                    _model.WindowInstances[signal.WindowName].transform.SetParent(signal.CustomParams.Parent);
                }
            }

            TryOpenWindowFromQueueAsync().WrapErrors();

            await UniTask.WaitWhile(() => _openingInProcess);

            if (!HasOpenWindow())
            {
                CallHudState(new HudState(_baseHudGroup));
            }
        }

        private async UniTask TryOpenWindowFromQueueAsync()
        {
            await UniTask.WaitUntil(IsInitialized);

            if (_model.WindowQueue.Count == 0 || _openingInProcess)
            {
                return;
            }
            _openingInProcess = true;

            //нужно для того что бы подождать добавления окон в очередь
            await UniTask.WaitForEndOfFrame(_gameManager.CorutoneRunner);

            //ходим по очереди пока там есть загруженные окна
            while (_model.WindowQueue.Count(w => w.WindowController != null) > 0)
            {
                if (_model.OpenedWindows.Any(x => !x.behaviour.AllowOpenWindowsOver))
                {
                    break; //есть открытое окно поверх которого нельзя ничего открывать
                }

                var checkAll = false;

                //ходим по очереди и открываем или убираем из очереди одно окно. если останутся окна пройдемся по очереди еще раз
                for (var i = 0; i < _model.WindowQueue.Count; i++)
                {
                    if (i == _model.WindowQueue.Count - 1)
                        checkAll = true;

                    var item = _model.WindowQueue[i];
                    if (item.WindowController == null)
                        continue; //окно не загрузилось

                    var window = item.WindowController;
                    var behaviour = item.WindowBehaviour;

                    if (_model.OpenedWindows.Count > 0 && !behaviour.CanOpenOverOtherWindows)
                        continue;

                    if (_model.OpenedWindows.Any(w => w.windowName == item.WindowName))
                        continue;//це вікно вже відкрите (закривається). зачекаємо поки закриється

                    if (_model.WindowQueue.Any(x => x.WindowController == null && x.Weight > item.Weight))
                        continue; //окно с большим весом не загрузилось. это не открываем раньше него

                    // открытие отменили, выбрасываем его из очереди
                    if (item.CancelOpening)
                    {
                        _model.WindowQueue.Remove(item);
                        checkAll = false;
                        break;
                    }

                    window.transform.SetAsLastSibling();

                    Image fader = null;

                    if (!window.DisableDefaultFader && window.DefaultMissClickEffect.HasFlag(WindowMissClickEffect.Block))
                    {
                        fader = GetFaderFromPool();
                        var parent = behaviour.WindowController.transform.parent;
                        fader.transform.SetParent(parent);
                        fader.transform.SetSiblingIndex(parent.transform.childCount - 2);
                    }

                    await behaviour.OpenWindowAsync(_model, fader, item.CustomParams, item.MissClickBehaviour, item.HudState, CallHudState, CallBaseHudState);

                    _model.OpenedWindows.Add((item.WindowName, behaviour));
                    _model.WindowQueue.Remove(item);

                    behaviour.WindowController.CompleteOpen();

                    // открытие отменили после запуска процеса открытия, закрываем после открытия
                    if (item.CancelOpening)
                        OnCloseWindow(new CloseWindowSignal(item.WindowName));

                    checkAll = false;

                    break;
                }

                //прошлись по всей очереди и не открыли ниодного окна. выходим отсюда
                if (checkAll)
                    break;
            }

            _openingInProcess = false;
        }

        //todo нужно вынести фейдер пулл в отдельный скрипт
        private Image GetFaderFromPool()
        {
            var fader = _faderPool.FirstOrDefault(f => !f.gameObject.activeSelf);
            if (fader == null)
            {
                fader = Object.Instantiate(_faderTemplate, _faderTemplate.transform.parent);
                fader.gameObject.name = "Fader" + fader.gameObject.GetInstanceID();
                _faderPool.Add(fader);
            }

            fader.gameObject.SetActive(true);
            return fader;
        }

        public override async UniTask InitializeAsync()
        {
            CreateModel(_diContainer, _assetService);
            await SpawnGuiAsync();
        }

        public void Tick()
        {
            if (Application.platform != RuntimePlatform.Android &&
                Application.platform != RuntimePlatform.WindowsEditor)
                return;
            

            if (!Input.GetKeyDown(KeyCode.Escape))
                return;
            
            if (HasOpenWindow())
            {
                var topWindow = GetOpenedWindows().Last();
                if (topWindow.State == WindowStatesEnum.Opened && topWindow.CloseButtonInteractable)
                    topWindow.FireClose();
            }
            else if(!HasWindowInQueue())
            {
                MessageBroker.Default.Publish(new OpenWindowSignal(BaseExitGameWindowController.PrefabName));
            }
        }
        private void CallBaseHudState()
        {
            CallHudState(new HudState(_baseHudGroup));
        }
        private void CallHudState(HudState state)
        {
            //if (!_gameManager.IsTutorialState())
            MessageBroker.Default.Publish(new SetHudStateSignal(state));
        }

        /*private void OnGameStateSignal(GameStateChangedSignal signal)
        {
            if (signal.GameState == GameState.Tutorial)
            {
                signalBus.Fire(new SetHudStateSignal(HudGroup.None));
            }
            else
            {
                if (HasOpenWindow())
                {
                    signalBus.Fire(new SetHudStateSignal(GetTopWindow().HudState));
                }
                else if (HasWindowInQueue())
                {
                    signalBus.Fire(new SetHudStateSignal(HudGroup.None));
                }
                else
                {
                    signalBus.Fire(new SetHudStateSignal(~HudGroup.None));
                }
            }
        }*/
    }
}