using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Behaviours;
using UApp.Core.InputOutput.Signals;
using System.Collections;
using UnityEngine;

namespace UApp.Client.Media.Behaviours
{
    /// <summary>
    /// Поведение камеры, реализующие состояние CameraBehaviourType.MoveToObject - движение камеры к указанному объекту.
    /// Сначала постепенно ускоряется, а затем движется с постоянной скоростью, пока не дсотигнет объекта.
    /// </summary>
    public class MoveToObjectCameraBehaviour : CommandStateCameraBehaviour<MoveToObjectCommandSignal>
    {
		public override CameraControlLayer Layer => CameraControlLayer.Move;
		private float _startMoveTime;
        private Coroutine _routine;

		protected override void BeginCommand()
		{
			_startMoveTime = Time.time;
			if (CurrentCommand.Instantly)
			{
				SetFinalPosition();
			}
			else
			{
				_routine = StartCoroutine(MoveRoutine());
			}
		}
        protected override void KillTween()
        {
			if (_routine != null)
			{
				StopCoroutine(_routine);
				_routine = null;
			}
        }

		private IEnumerator MoveRoutine()
		{
			Vector2 delta, newDelta;
			Vector3 position;
			do
			{
				position = camTransform.position;

				delta = CurrentCommand.Position - position;
				var speed = GetSpeed(Time.time - _startMoveTime);
				var toObject = delta.normalized;

				position += (Vector3)toObject * speed * Time.deltaTime;

				newDelta = CurrentCommand.Position - position;
				camTransform.position = TrimPosition(position);
				yield return null;
			}
			while (newDelta.sqrMagnitude < 0.01f || newDelta.sqrMagnitude > delta.sqrMagnitude);
			SetFinalPosition();
		}
		public void SetFinalPosition()
		{
			var position = CurrentCommand.Position;
			position.z = camTransform.position.z;
			camTransform.position = position;

			camTransform.position = TrimPosition(position);
			CompleteCommand();
		}

		private float GetSpeed(float moveTime)
		{
			if (moveTime < cameraSettings.SpeedUpTimeOnMoveToObject)
			{
				var ratio = moveTime / cameraSettings.SpeedUpTimeOnMoveToObject;
				ratio = Mathf.Clamp01(ratio);
				return Mathf.Sqrt(ratio) * cameraSettings.MaxSpeedOnMoveToObject;
			}

			return cameraSettings.MaxSpeedOnMoveToObject;
		}
	}
}
