using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Behaviours;
using UApp.Core.InputOutput.Signals;
using UniRx;
using UnityEngine;

namespace UApp.Client.Media.Behaviours
{
    /// <summary>
    /// Поведение камеры, реализующие состояние CameraBehaviourType.Zoom - зум на основе пользовательского ввода.
    /// При включении подписывается на сигнал OnZoomFinished, чтобы понять, когда игрок закончил зум.
    /// После этого, если зум выходил за рамки дозволенного - возращается в разрешенные рамки и поведение выключается.
    /// Поведение самостоятельно выключается.
    /// </summary>
    public class UserZoomCameraBehaviour : BaseCameraBehaviour
	{
		public override CameraControlLayer Layer => CameraControlLayer.Zoom;
		private float _targetZoom = 100;
		private float _currentZoom = 100;
		private bool _zoomSelf;

        private void OnEnable()
        {
            _currentZoom = camera.orthographicSize;
			_targetZoom = cameraSettings.DefaultCameraSize;
			InitSubscriptions();
            _zoomSelf = false;
        }
        public override void Enable()
		{
			if (enabled)
				return;

			base.Enable();

			_currentZoom = _targetZoom = camera.orthographicSize;
			_zoomSelf = false;
		}
        protected override void InitSubscriptions()
        {
			MessageBroker.Default.Receive<TwoFingersDragStartSignal>().Subscribe(OnZoomStart).AddTo(_subscribtions);
            MessageBroker.Default.Receive<TwoFingersDragFinishSignal>().Subscribe(OnZoomFinished).AddTo(_subscribtions);
        }
        public override void Disable()
		{
			if (!enabled)
				return;

			base.Disable();
		}

		private void OnZoomStart(TwoFingersDragStartSignal signal)
		{
            _zoomSelf = false;
        }
        /// <summary>
        /// Когда зум игроком завершен - обрезаем текущий зум в разрешенных рамках и переходим в "состояние" _zoomSelf = true;
        /// </summary>
        private void OnZoomFinished(TwoFingersDragFinishSignal signal)
		{
			_targetZoom = Mathf.Clamp(_targetZoom, cameraSettings.MinCameraSize, cameraSettings.MaxCameraSize);
			_zoomSelf = true;
		}

		private void Update()
		{
			// Пока зум камеры управляется игроком
			if (!_zoomSelf)
			{
				_targetZoom -= inputModel.ZoomDelta * zoomRatio;
				_targetZoom = Mathf.Clamp(_targetZoom, cameraSettings.MinElasticCameraSize, cameraSettings.MaxElasticCameraSize);
			}

			// Для Lerp далее используется Time.deltaTime, чтобы зум менялся примерно с одной скоростью
			// Что бы просадки fps не сломали зум - обрезаем зум до приемлемых значений
			var deltaTime = Mathf.Clamp(Time.deltaTime, 0, 0.08f);
			_currentZoom = Mathf.Lerp(_currentZoom, _targetZoom, deltaTime * cameraSettings.ZoomLerpMultiplier);
			_currentZoom = Mathf.Clamp(_currentZoom, cameraSettings.MinElasticCameraSize, cameraSettings.MaxElasticCameraSize);

			if (Mathf.Abs(_targetZoom - _currentZoom) < 0.01)
			{
				_currentZoom = _targetZoom;
				if (_zoomSelf)
				{
				}
			}

			SetOrthographicSize(_currentZoom);

			// Если переместить камеру на край карты, и отдалить ее мы можем увидеть область за картой
			// Так что мы выставляем камере ее текущую позицию которая будет скоректирована с учетом нового зума
			SetTrimmedPosition(camTransform.localPosition);
		}
	}
}
