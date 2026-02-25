using DG.Tweening;
using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Behaviours;
using UApp.Core.InputOutput.Signals;
using UnityEngine;

namespace UApp.Client.Media.Behaviours
{
    /// <summary>
    /// Поведение камеры, реализующие состояние CameraBehaviourType.MoveToAndZoomTo - перемещение в указанные мировые координаты и 
    /// зум в указанное значение.
    /// </summary>
    public class MoveAndZoomToCameraBehaviour : CommandStateCameraBehaviour<MoveAndZoomToCommandSignal>
	{
		public override CameraControlLayer Layer => CameraControlLayer.Zoom | CameraControlLayer.Move;

		private Tween _zoomTween;
		private Tween _moveTween;
		protected override void BeginCommand()
		{
			Vector3 targetPosition = TrimPosition(CurrentCommand.Position);
			targetPosition.z = camTransform.localPosition.z;
			var duration = Mathf.Max(cameraSettings.TimeToSetZoom, cameraSettings.GetTimeToMoveToPosition(Vector3.Distance(camTransform.localPosition, targetPosition)));

			SetTargetZoom(CurrentCommand.ZoomToValue, CurrentCommand.Instantly, duration);

			//должен быть вторым - разные обработки окончания твинов
			SetTargetPosition(targetPosition, CurrentCommand.Instantly, duration);
		}

		protected override void KillTween()
		{
			if (_zoomTween != null && _zoomTween.IsActive())
				_zoomTween.Kill();

			if (_moveTween != null && _moveTween.IsActive())
				_moveTween.Kill();
		}

		/// <summary>
		/// Устанавливает зум камеры в нужное значение
		/// </summary>
		/// <param name="zoom">Обрезается до диапазона от 0 до 1. Где 0 - соответствует максимальному приближению в игре, 1 - отдалению.</param>
		private void SetTargetZoom(float zoom, bool instantly, float duration)
		{
			zoom = Mathf.Clamp01(zoom);

			var targetZoom = cameraSettings.MinCameraSize + (cameraSettings.MaxCameraSize - cameraSettings.MinCameraSize) * zoom;

			if (instantly)
			{
				camera.orthographicSize = targetZoom;
				CaluclateCameraSizeCachedValues();
				SetTrimmedPosition(camTransform.localPosition);
			}
			else
			{
				_zoomTween = camera
					.DOOrthoSize(targetZoom, duration)
					.SetEase(Ease.InOutQuad)
					// Если переместить камеру на край карты, и отдалить ее мы можем увидеть область за картой
					// Так что мы пересчитваем параметры зависящие от OrthographicSize и выставляем камере ее текущую позицию, которая
					// будет скоректирована с учетом нового зума
					.OnUpdate(() =>
					{
						CaluclateCameraSizeCachedValues();
						SetTrimmedPosition(camTransform.localPosition);
					});
			}
		}

		private void SetTargetPosition(Vector3 targetPosition, bool instantly, float duration)
		{
			if (instantly)
			{
				camTransform.localPosition = targetPosition;
				CompleteCommand();
				base.Disable();
			}
			else
			{
				_moveTween = camTransform
					.DOLocalMove(targetPosition, duration)
					.SetEase(Ease.InOutQuad)
					.OnComplete(CompleteCommand);
			}
		}
	}
}