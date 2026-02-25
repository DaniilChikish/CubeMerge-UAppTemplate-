using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Behaviours;
using UnityEngine;

namespace UApp.Client.Media.Behaviours
{
	/// <summary>
	/// Поведение камеры, реализующие состояние CameraBehaviourType.TrackBorder. 
	/// Поведение двигает камеру в направлении границы экрана, если курсор находится на краю экрана.
	/// Растояние от края экарана для начала движения задано в настройках камеры в дюймах.
	/// Скорость перемещения тем больше, чем ближе палец к краю экрана. Зависимость квадратическая.
	/// </summary>
	public class TrackBorderCameraBehaviour : BaseCameraBehaviour
	{
        public override CameraControlLayer Layer => CameraControlLayer.Move;

        private void Update()
		{
			if (inputModel.InputState == InputState.Wait)
				return;

			Vector2 newPosition = camTransform.localPosition;
			var speedVector = Vector2.zero;

			var touchPosInInches = inputModel.TouchPosition / Screen.dpi;

			//Положение от противоположного края экрана
			var touchInvertedPosInInches = (new Vector2(Screen.width, Screen.height) - inputModel.TouchPosition) / Screen.dpi;

			if (touchPosInInches.x < cameraSettings.BorderDistance)
			{
				var ratio = 1 - touchPosInInches.x / cameraSettings.BorderDistance;
				ratio *= ratio;
				speedVector = Vector2.left * ratio;
			}
			else if (touchInvertedPosInInches.x < cameraSettings.BorderDistance)
			{
				var ratio = 1 - (touchInvertedPosInInches.x) / cameraSettings.BorderDistance;
				ratio *= ratio;
				speedVector = Vector2.right * ratio;
			}

			if (touchPosInInches.y < cameraSettings.BorderDistance)
			{
				var ratio = 1 - touchPosInInches.y / cameraSettings.BorderDistance;
				ratio *= ratio;
				speedVector += Vector2.down * ratio;
			}
			else if (touchInvertedPosInInches.y < cameraSettings.BorderDistance)
			{
				var ratio = 1 - (touchInvertedPosInInches.y) / cameraSettings.BorderDistance;
				ratio *= ratio;
				speedVector += Vector2.up * ratio;
			}

			speedVector *= cameraSettings.MoveSpeed;
			newPosition += speedVector * Time.deltaTime;

			SetTrimmedPosition(newPosition);
		}
	}
}
