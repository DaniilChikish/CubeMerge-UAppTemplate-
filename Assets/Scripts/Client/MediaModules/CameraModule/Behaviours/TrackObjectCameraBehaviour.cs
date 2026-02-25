using UApp.Client.Media.Interpolation;
using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Behaviours;
using UApp.Core.InputOutput.Signals;
using UnityEngine;

namespace UApp.Client.Media.Behaviours
{
	/// <summary>
	/// Поведение камеры реализующие состояние CameraBehaviourType.TrackObject - слежение камеры за объектом на карте
	/// </summary>
	public class TrackObjectCameraBehaviour : CommandStateCameraBehaviour<TrackObjectCommandSignal>
	{
		public override CameraControlLayer Layer => CameraControlLayer.Move;

		[SerializeField]
		private InterpolateTweenPositionController currentInterpolator;

		private IInterpolatePositionController _interpolatePosition;

		protected override void Awake()
		{
			base.Awake();
			SetInterpolatePosition(currentInterpolator);
		}

		private void SetInterpolatePosition(IInterpolatePositionController interpolatePosition)
		{
			if (_interpolatePosition != null)
				_interpolatePosition.Dispose();

			_interpolatePosition = interpolatePosition;
		}
		protected override void BeginCommand()
		{
			_interpolatePosition.SetTransformOfMoving(camTransform);
		}
		protected override void KillTween()
		{
		}
		public override void Disable()
		{
			base.Disable();

			_interpolatePosition.Dispose();
		}

		private void Update()
		{
			if (Working)
				UpdateInterpolate();
		}

		private void UpdateInterpolate()
		{
			if (CurrentCommand != null)
				_interpolatePosition.CallInterpolate(TrimPosition(CurrentCommand.Position));
		}
	}
}