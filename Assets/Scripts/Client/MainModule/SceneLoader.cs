using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UApp.Client.Configs;
using UApp.Client.Managers;
using UApp.Client.UI.Windows;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UApp.Core.UI.Interfaces;
using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Behaviors;
using UniRx;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace UApp.Client.Installers
{
    /// <summary>
    /// Завантажує Main сцену
    /// </summary>
    public class SceneLoader : BaseAsyncBootable
    {
        private float _progress;
        private GameManager _gameManager;
        private List<IInitializableMono> _initializableMono;

        public SceneLoader(GameManager gameManager) : base()
        {
            _gameManager = gameManager;
            _initializableMono = new List<IInitializableMono>();
        }

        protected override List<Type> Dependencies => new List<Type> { typeof(IWindowManager), typeof(IAuthenticationManager), typeof(IPublicModelProvider), typeof(IRuntimeModelProvider), typeof(IAddressableLoadingManager) };

        public override float LoadingWeight => 250;

        public string ActiveSceneName { get; private set; } = "None";

        public override float GetLoadingProgress()
        {
            return _progress;
        }

        public override async UniTask InitializeAsync()
        {
            var sceneName = GameConstants.MainSceneName;
            await FirstSceneLoad(sceneName);
            Debug.Log("Set hud not none");
            MessageBroker.Default.Publish(new SetBaseHudStateSignal(~Core.UI.HUD.HudGroup.None));
        }

        private async UniTask FirstSceneLoad(string sceneName)
        {
            ActiveSceneName = sceneName;

            var loadSceneOperation = Addressables.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            while (!loadSceneOperation.IsDone)
            {
                await UniTask.NextFrame();
                _progress = loadSceneOperation.PercentComplete * 0.5f;
            }

            Scene scene = SceneManager.GetSceneByBuildIndex(0);

            if (scene.IsValid())
            {
                await SceneManager.UnloadSceneAsync(scene);
            }

            _progress = 0.6f;
            _initializableMono.ForEach((x) => x.Initialize());
            _progress = 0.7f;
            await UniTask.Delay(100); //уповільнення для плавності

            var tasks = _initializableMono.Select(x => x.InitializeAsync());
            await UniTask.WhenAll(tasks);

            await UniTask.Delay(100); //уповільнення для плавності
            _progress = 1f;
        }

        public async UniTask LoadScene(string sceneName)
        {
            ActiveSceneName = sceneName;

            Debug.Log("Load new scene");
            var scenePrev = SceneManager.GetActiveScene();
            MessageBroker.Default.Publish(new OpenWindowSignal(PendingProcessWindow.PrefabName) {
                CustomParams = new Core.UI.Windows.Controllers.BaseWindowParams()
                {
                    WindowBehaviourType = typeof(CloseOtherWindowBehaviour)
                }
            });

            await UniTask.Delay(200); //уповільнення для плавності

            if (_initializableMono.Count > 0)
            {
                _initializableMono.ForEach((x) => x.Dispose());
                _initializableMono.Clear();
            }

            var loadSceneOperation = Addressables.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            while (!loadSceneOperation.IsDone)
            {
                await UniTask.NextFrame();
                _progress = loadSceneOperation.PercentComplete;
            }

            await SceneManager.UnloadSceneAsync(scenePrev);

            _initializableMono.ForEach((x) => x.Initialize());

            await UniTask.Delay(100); //уповільнення для плавності

            var tasks = _initializableMono.Select(x => x.InitializeAsync());
            await UniTask.WhenAll(tasks);

            await UniTask.Delay(100); //уповільнення для плавності

            MessageBroker.Default.Publish(new CloseWindowSignal(PendingProcessWindow.PrefabName));
            MessageBroker.Default.Publish(new SceneLoaded(sceneName));
        }

        public void RegisterForInit(IInitializableMono mono)
        {
            _initializableMono.Add(mono);
        }
    }
}