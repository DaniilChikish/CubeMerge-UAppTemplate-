using DG.Tweening;
using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Behaviours;
using UApp.Core.InputOutput.Signals;
using UnityEngine;

namespace UApp.Client.Media.Behaviours
{
    /// <summary>
    /// Поведение камеры, реализующие состояние CameraBehaviourType.MoveToPoint - движение камеры в указанное положение
    /// Указанное значение обрезается методом TrimPosition, чтобы камера не уехала куда не надо.
    /// Использует твин, чтобы установить нужное положение камеры.
    /// </summary>
    public class MoveToPositionCameraBehaviour : CommandStateCameraBehaviour<MoveToPositionCommandSignal>
    {
		public override CameraControlLayer Layer => CameraControlLayer.Move;
		private Tween _currentTween;

        protected override void BeginCommand()
        {
			Vector3 targetPosition = TrimPosition(CurrentCommand.Position);
			targetPosition.z = camTransform.localPosition.z;

			if (CurrentCommand.Instantly)
			{
				camTransform.localPosition = targetPosition;
				CompleteCommand();
				base.Disable();
			}
			else
			{
				var motionTime = CurrentCommand.CustomMotionTime ?? cameraSettings.GetTimeToMoveToPosition(Vector3.Distance(camTransform.localPosition, targetPosition));
				_currentTween = camTransform
					.DOLocalMove(targetPosition, motionTime)
					.SetEase(Ease.InOutQuad)
					.OnComplete(CompleteCommand);
			}
		}

		protected override void KillTween()
		{
			if (_currentTween != null && _currentTween.IsActive())
				_currentTween.Kill();
		}
	}
}