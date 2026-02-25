using Cysharp.Threading.Tasks;
using UApp.Client.Managers;
using UApp.Client.UI.HUD;
using UApp.Core.Main.Signals;
using UApp.Core.UI.Windows.Components;
using System.Collections;
using UniRx;
using UnityEngine;
using Utility.Extensions;
using Zenject;

namespace UApp.Core.UI.HUD.Controllers
{
    /// <summary>
    /// Контроллер экрана загрузки. Является частью HUD. Скрывается пока не нужен.
    /// </summary>
    public abstract class BaseLoadingScreenController : MonoBehaviour
    {
        /// <summary>
        /// Частота обновления полосы загрузки в секунду
        /// </summary>
        [SerializeField] private int _barUpdateRate = 1;

        private IAddressableLoadingManager _addressableLoadingManager;
        private BaseWindowAnimationComponent[] _animationComponents;
        private GetLoadingStatusCallBackSignal _updateSignal;
        private Coroutine _updateRoutine;

        [Inject]
        private void Inject(IAddressableLoadingManager addressableLoadingManager)
        {
            _addressableLoadingManager = addressableLoadingManager;
            MessageBroker.Default.Receive<LoadingScreenSetActiveSignal>().Subscribe(OnLoadingScreenSetActiveSignal).AddTo(this);
            MessageBroker.Default.Receive<AddressableLoadingStartSignal>().Subscribe(OnAddressableLoadingStart).AddTo(this);
            MessageBroker.Default.Receive<AddressableLoadingFinishSignal>().Subscribe(OnAddressableLoadingFinish).AddTo(this);
        }
        
        
        private void Awake()
        {
            _animationComponents = GetComponentsInChildren<BaseWindowAnimationComponent>();
            gameObject.SetActive(false);
            _updateSignal = new GetLoadingStatusCallBackSignal(UpdateBar);
        }

        private void OnAddressableLoadingStart(AddressableLoadingStartSignal signal)
        {
            PreloadingScreenController.Instance.LoadingStatusText.gameObject.SetActive(true);
            _updateSignal = new GetLoadingStatusCallBackSignal(UpdateDownloadingBar);
        }

        private void OnAddressableLoadingFinish(AddressableLoadingFinishSignal signal)
        {
            PreloadingScreenController.Instance.LoadingStatusText.gameObject.SetActive(false);
            _updateSignal = new GetLoadingStatusCallBackSignal(UpdateBar);
        }

        /// <summary>
		/// Обработка сигнала активации/деактивации экрана загрузки
		/// </summary>
		/// <param name="signal"></param>
		private async void OnLoadingScreenSetActiveSignal(LoadingScreenSetActiveSignal signal)
        {
            if (signal.Enabled)
            {
                gameObject.SetActive(true);
                _updateRoutine = StartCoroutine(BarUpdateRoutine());
                await BeforeOpen();
                if (!signal.Instantly)
                {
                    await AnimateOpenAsync();
                }
            }
            else
            {
                PreloadingScreenController.Instance.ProgressBar.SetFullBar(async () => await OnBarComplete(signal.Instantly), .5f);
            }
        }

        protected virtual async UniTask OnBarComplete(bool instantly)
        {
            UpdateBarText();
            if (_updateRoutine != null)
            {
                StopCoroutine(_updateRoutine);
            }
            if (!instantly)
            {
                await UniTask.WhenAll(AnimateCloseAsync(), PreloadingScreenController.Instance.Release());
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(false);
            }

            AfterClose();
        }

        protected abstract UniTask BeforeOpen();

        protected virtual void AfterClose()
        {
            //сначала сигнал потом GameEventSignal. Важно для TutorialManager 
            MessageBroker.Default.Publish(new OnLoadingScreenClosedSignal());
            MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.LoadingScreenClosed));
        }

        /// <summary>
        /// Процесс для периодической отправки запроса на обновление значения прогресса.
        /// </summary>
        /// <returns></returns>
        private IEnumerator BarUpdateRoutine()
        {
            do
            {
                yield return new WaitForSeconds(1f / _barUpdateRate);
                MessageBroker.Default.Publish(_updateSignal);
            } while (true);
        }

        /// <summary>
        /// Отображение статуса при загрузки аддрессаблов
        /// </summary>
        /// <param name="obj"></param>
        private void UpdateDownloadingBar(float obj)
        {
            PreloadingScreenController.Instance.ProgressBar.FillAmount = _addressableLoadingManager.GetLoadingProgress();
            PreloadingScreenController.Instance.LoadingStatusText.text = _addressableLoadingManager.LoadedMb().ToString("0.00") + " Mb";
        }

        /// <summary>
        /// Метод для установки фактического значения прогресса загрузки
        /// </summary>
        /// <param name="progress"></param>
        private void UpdateBar(float progress)
        {
            PreloadingScreenController.Instance.ProgressBar.FillAmount = progress;
            UpdateBarText();
        }

        /// <summary>
        /// Обновить текстовку прогресс бара
        /// </summary>
        protected void UpdateBarText()
        {
            PreloadingScreenController.Instance.LoadingStatusText.text = PreloadingScreenController.Instance.ProgressBar.FillAmountViewPercentage.ToString() + "%";
        }

        #region Animation

        /// <summary>
        /// Анимация появления экрана загрузки
        /// </summary>
        /// <returns></returns>
        private async UniTask AnimateOpenAsync()
        {
            if (_animationComponents != null && _animationComponents.Length > 0)
            {
                await UniTask.WhenAll(_animationComponents.Select(x => x.OpenAsync()));
            }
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

        #endregion
    }
}
