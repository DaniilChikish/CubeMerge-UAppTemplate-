using DG.Tweening;
using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Behaviours;
using UApp.Core.InputOutput.Signals;
using UnityEngine;
using Utility;

namespace UApp.Client.Media.Behaviours
{
    /// <summary>
    /// Поведение камеры, реализующие состояние CameraBehaviourType.SetZoom - зум в указанное значение.
    /// Использует твин, чтобы установить нужный зум для камеры.
    /// </summary>
    public class ZoomToValueCameraBehaviour : CommandStateCameraBehaviour<ZoomToCommandSignal>
    {
		public override CameraControlLayer Layer => CameraControlLayer.Zoom;
		private Tween _currentTween;
		private Coroutine _coroutine;

		protected override void BeginCommand()
		{
			float duration = 0;
			if (!CurrentCommand.Instantly)
			{
				if (CurrentCommand.CustomMotionTime.HasValue)
				{
					duration = CurrentCommand.CustomMotionTime.Value;
				}
				else
				{
					duration = cameraSettings.TimeToSetZoom;
				}
			}
			SetTargetZoom(CurrentCommand.ZoomToValue, duration);
		}

		protected override void KillTween()
		{
			if (_coroutine != null)
			{
				StopCoroutine(_coroutine);
				_coroutine = null;
			}
		}

		/// <summary>
		/// Устанавливает зум камеры в нужное значение
		/// </summary>
		/// <param name="zoom">Обрезается до диапазона от 0 до 1. Где 0 - соответствует максимальному приближению в игре, 1 - отдалению.</param>
		private void SetTargetZoom(float zoom, float duration)
		{
			zoom = Mathf.Clamp01(zoom);

			var targetZoom = cameraSettings.MinCameraSize + (cameraSettings.MaxCameraSize - cameraSettings.MinCameraSize) * zoom;

			if (duration == 0)
			{
				camera.orthographicSize = targetZoom;
				CaluclateCameraSizeCachedValues();
				SetTrimmedPosition(camTransform.localPosition);
				CompleteCommand();
			}
			else
			{
				_coroutine = StartCoroutine(AnimationRoutine.SinusCameraOrtoSize(camera, targetZoom, duration, OnUpdateZoom, CompleteCommand));
			}
		}
		private void OnUpdateZoom()
		{
			CaluclateCameraSizeCachedValues();
			SetTrimmedPosition(camTransform.localPosition);
		}
	}
}