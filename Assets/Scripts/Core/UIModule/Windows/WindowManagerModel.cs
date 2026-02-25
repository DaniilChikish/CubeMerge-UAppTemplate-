using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using UApp.Core.UI.HUD;
using UApp.Core.UI.Interfaces;
using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Behaviors;
using UApp.Core.UI.Windows.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace UApp.Core.UI.Windows
{
    /// <summary>
    /// Храним инстантиированые окна, очередь окон и открытые окна
    /// </summary>
    public class WindowManagerModel
    {
        private readonly IAssetService _assetService;
        private readonly DiContainer _diContainer;

        public WindowManagerModel(DiContainer diContainer, IAssetService assetService)
        {
            _assetService = assetService;
            _diContainer = diContainer;
        }

        /// <summary>
        /// Храним в словаре инстантиированное окно до тех пор, пока не вызываем метод закрытия с BaseWindow.releaseWindowAfterClose. 
        /// Используем словарь для ускорения повторного открытия окна (как пулл)
        /// </summary>
        public readonly Dictionary<string, IWindowController> WindowInstances =
            new Dictionary<string, IWindowController>();

        public readonly List<QueueItem> WindowQueue = new List<QueueItem>();
        
        /// <summary>
        /// Открытые окна
        /// Окна которые в процессе закрытия тоже тут
        /// Не Dictionary что бы был четкий порядок елементов
        /// </summary>
        public readonly List<(string windowName, BaseWindowBehaviour behaviour)> OpenedWindows = new List<(string, BaseWindowBehaviour)>();

        public async UniTask InstantiateWindowAsync(string windowName, Transform windowParent)
        {
            var prefab = await GetWindowPrefab(windowName);
            var instance = _diContainer.InstantiatePrefab(prefab, windowParent);
            instance.name = windowName;
            instance.SetActive(false);
            var window = instance.GetComponent<IWindowController>();
            window.Initialize();
            window.ResetTransform();

            WindowInstances.Add(windowName, window);
        }

        protected virtual async UniTask<GameObject> GetWindowPrefab(string windowName)
        {
            var prefabName = GetPrefabName(windowName);
            return await _assetService.GetAssetAsync<GameObject>(prefabName, GetType());
        }
        
        /// <summary>
        /// Удалить и выгрузить окно из памяти
        /// </summary>
        /// <param name="windowName"></param>
        public virtual void ReleaseWindowInstance(string windowName)
        {
            if (!WindowInstances.ContainsKey(windowName))
                return;

            Object.Destroy(WindowInstances[windowName].gameObject);
            WindowInstances.Remove(windowName);
            var prefabName = GetPrefabName(windowName);
            _assetService.ReleaseAsset(prefabName, GetType());
        }

        private string GetPrefabName(string windowName)
        {
            return $"Windows/{windowName}.prefab";
        }

        /// <summary>
        /// Получить поведение окна которое сейчас открыто
        /// </summary>
        /// <param name="windowName"></param>
        /// <returns></returns>
        public BaseWindowBehaviour GetOpenedWindow(string windowName)
        {
            if (OpenedWindows.Count == 0 || OpenedWindows.All(x => x.windowName != windowName))
                return null;

            return OpenedWindows.First(x => x.windowName == windowName).behaviour;
        }

        /// <summary>
        /// Окно на данный момент открыто
        /// </summary>
        /// <param name="windowName"></param>
        /// <returns></returns>
        public bool IsWindowOpened(string windowName)
        {
            return OpenedWindows.Any(w => w.windowName == windowName && (w.behaviour.WindowController.State != WindowStatesEnum.Closing && w.behaviour.WindowController.State != WindowStatesEnum.Closed));
        }

        /// <summary>
        /// Окно на данный момент открывается
        /// </summary>
        /// <param name="windowName"></param>
        /// <returns></returns>
        public bool IsWindowOpening(string windowName)
        {
            return WindowQueue.Any(x => x.WindowName == windowName);
        }
        
        public bool IsWindowOpening<T>() where T : IWindowController
        {
            return WindowQueue.Any(x => x.WindowController is T);
        }
        
        public QueueItem GetWindowFromQueue<T>() where T : IWindowController
        {
            return WindowQueue.FirstOrDefault(x => x.WindowController is T);
        }

        public bool HasWindowsInQueue() => WindowQueue.Count > 0;

        /// <summary>
        /// Окно на данный момент открыто или в процесе открытия
        /// </summary>
        /// <param name="windowName"></param>
        /// <returns></returns>
        public bool AlreadyOpeningOrOpened(string windowName)
        {
            //окно уже открываеться либо уже открыто и тогда нельзя открыть 
            bool existsInQueue = IsWindowOpening(windowName);
            bool existsInOpenedWindows = IsWindowOpened(windowName);

            return existsInQueue || existsInOpenedWindows;
        }

        /// <summary>
        /// Добавить окно в очередь на открытие
        /// </summary>
        /// <param name="signal"></param>
        public virtual void AddWindowToQueue(OpenWindowSignal signal)
        {
            var windowBehaviour = CreateBehaviour(signal.CustomParams.WindowBehaviourType);

            windowBehaviour.AddWindowToQueue(this, signal);

            if (WindowInstances.ContainsKey(signal.WindowName))
            {
                //Если есть инстанс окна тогда сразу его вставляем в елемент, содержащийся в очереди
                SetInstanceToQueueItem(signal.WindowName, signal.CustomParams.WindowBehaviourType);
            }
        }
        
        /// <summary>
        /// удаляет окно из очереди
        /// </summary>
        /// <param name="windowName"></param>
        /// <returns></returns>
        public bool RemoveWindowFromQueue(string windowName)
        {
            var queueItem = WindowQueue.FirstOrDefault(w => w.WindowName == windowName);
            if (queueItem == null)
                return false;
            
            WindowQueue.Remove(queueItem);
            return true;
        }

        /// <summary>
        /// Если окно уже инстантиировано тогда можно его вставить в елемент, содержащийся в очереди
        /// </summary>
        /// <param name="windowName"></param>
        /// <param name="windowBehavioursType"></param>
        public void SetInstanceToQueueItem(string windowName, Type windowBehavioursType)
        {
            var queueItem = WindowQueue.FirstOrDefault(x => x.WindowName == windowName);

            if (queueItem == null) return;
            queueItem.WindowController = WindowInstances[windowName];
            queueItem.WindowBehaviour.WindowController = WindowInstances[windowName];
        }

        private BaseWindowBehaviour CreateBehaviour(Type behavioursType)
        {
            if (behavioursType == null)
            {
                return Activator.CreateInstance(typeof(NormalWindowBehaviour)) as BaseWindowBehaviour;
            }

            return Activator.CreateInstance(behavioursType) as BaseWindowBehaviour;
        }
    }

    public class QueueItem
    {
        public string WindowName;
        public IWindowController WindowController;
        public WindowMissClickEffect? MissClickBehaviour;
        public HudState HudState;
        public int Weight;
        public BaseWindowBehaviour WindowBehaviour;
        public BaseWindowParams CustomParams;

        /// <summary>
        /// Окно попытались закрыть пока оно открывалось.
        /// Выбросим его из очереди окон или если оно начало открыватся то закрываем после открытия
        /// </summary>
        public bool CancelOpening;
    }
}