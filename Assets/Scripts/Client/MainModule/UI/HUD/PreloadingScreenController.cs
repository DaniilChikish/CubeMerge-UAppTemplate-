using System;
using Cysharp.Threading.Tasks;
using UApp.Core.UI.Components;
using UApp.Core.UI.Windows.Components;
using TMPro;
using UnityEngine;

namespace UApp.Client.UI.HUD
{
    /// <summary>
    /// Коннтроллер экрана предзагрузки. 
    /// Синглтон.
    /// Кроме контроля визуала, черз синглтон обеспечивает доступ к прогрессбару для логики загрузки окна.
    /// На старте:
    ///   * запускает загрузку сцены Main;
    ///   * своего радителя (HUD) делает DontDestroyOnLoad.
    /// На каждом актуализирует прогресс бар в соответствии с прогрессом загрузки сцены.
    /// Когда основной функционал загрузки игры начнет работу - он сделает этот оъект своей сестрой (Sibling).
    /// Когда основной функционал загрузки закнчит работу - он вызовет Release, который запустит анимацию закрыти и удалит 
    /// этот объект и его старого родителя (HUD из PreLoading scene).
    /// </summary>
    public class PreloadingScreenController : MonoBehaviour
    {
        private static PreloadingScreenController _instance;
        public static PreloadingScreenController Instance => _instance;

        [SerializeField] private SmoothSliderBar _progressBar;
        [SerializeField] private TextMeshProUGUI _loadingStatus;
        [SerializeField] private BaseWindowAnimationComponent[] _animationComponents;

        private GameObject _baseHud;

        public SmoothSliderBar ProgressBar => _progressBar;
        public TextMeshProUGUI LoadingStatusText => _loadingStatus;
        //public float LoadMainScenePersentage => _loadMainScenePersentage;

        private void Awake()
        {

        }

        private void OnEnable()
        {
            _instance = this;
            _baseHud = transform.parent.gameObject;
            _baseHud.transform.SetParent(null);
            DontDestroyOnLoad(_baseHud);
        }

        private void Start()
        {

            
        }

        /// <summary>
        /// Запускает анимацию закрыти и затем удаляет объект и его прежнего родителя (HUD из PreLoading scene)
        /// </summary>
        /// <returns></returns>
        public async UniTask Release()
        {
            await AnimateCloseAsync();
            Destroy(_baseHud);
            Destroy(gameObject);
        }

        /// <summary>
        /// Анимация скрытия экрана загрузки
        /// </summary>
        /// <returns></returns>
        private async UniTask AnimateCloseAsync()
        {
            if (_animationComponents != null && _animationComponents.Length > 0)
            {
                await UniTask.WhenAll(_animationComponents.Select(x => x.CloseAsync()));
                foreach (var animationComponent in _animationComponents)
                {
                    animationComponent.Reset();
                }
            }
        }
    }
}