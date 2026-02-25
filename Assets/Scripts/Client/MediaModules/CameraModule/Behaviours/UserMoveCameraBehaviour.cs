using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Behaviours;
using UApp.Core.InputOutput.Signals;
using UApp.Core.Main.Interfaces;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Client.Media.Behaviours
{
    /// <summary>
    /// Поведение камеры реализующие состояние CameraBehaviourType.Move - движение камеры на основе пользовательского ввода
    /// Подписывается на сигнал OnDragFinish, чтобы по окончанию продолжить движение по инерции
    /// </summary>
    public class UserMoveCameraBehaviour : BaseCameraBehaviour
	{
		public override CameraControlLayer Layer => CameraControlLayer.Move;

		private Vector2 _targetPosition = Vector2.zero;
		private Vector2 _currentSpeed = Vector2.zero;
		private bool _isMoveByInertia = false;

		// TODO: remove. For Debug
		[SerializeField, Range(0f, 0.99f)] float speedLerp = 0.1f;

		[Inject] IGameManager _gameManager;

		public override void Enable()
		{
			_isMoveByInertia = false;
			_targetPosition = camTransform.localPosition;
			_currentSpeed = Vector2.zero;

			if (enabled)
				return;

			base.Enable();
		}
        protected override void InitSubscriptions()
        {
			MessageBroker.Default.Receive<DragFinishSignal>().Subscribe(OnDragFinish).AddTo(_subscribtions);
        }

        public override void Disable()
		{
			if (!enabled)
				return;

			base.Disable();
		}

		private void OnDragFinish(DragFinishSignal signal)
		{
			if (cameraSettings.IsIntertiaMoveAvailable)
			{
				_isMoveByInertia = true;
			}
			else
			{
				Disable();
			}
		}

		private void Update()
		{
			//if (_gameManager.GameState == GameState.Default)
			{
				if (_isMoveByInertia)
				{
					MoveByInertia();
				}
				else
				{
					_targetPosition -= inputModel.DragFrameDelta * zoomRatio;
					GoToTargetPosition();
				}
			}
		}

		/// <summary>
		/// Логика движения по инерции. 
		/// </summary>
		private void MoveByInertia()
		{
			Vector2 currentPos = camTransform.localPosition;
			currentPos += _currentSpeed * Time.deltaTime;

			SetTrimmedPosition(currentPos);

			var newSpeed = _currentSpeed -
				_currentSpeed.normalized * CalculateProgressiveDeceleration(_currentSpeed.magnitude) * Time.deltaTime;

			// Если скорость пртблтжаентся к нулю
			// Или скорость поменяла свое направление (стала отрицательной)
			if (_currentSpeed.sqrMagnitude < 0.0001 ||
				Mathf.Sign(_currentSpeed.x) != Mathf.Sign(newSpeed.x) ||
				Mathf.Sign(_currentSpeed.y) != Mathf.Sign(newSpeed.y))
			{
				return;
			}

			_currentSpeed = newSpeed;
		}

		private float CalculateProgressiveDeceleration(float speed)
		{
			// Пока камера двигается быстро, ее замедление приближается к значению MoveByInertiaDeceleration
			// Но чем меньше скорость камеры, тем ближе замедление к 3 * MoveByInertiaDeceleration.
			var baseDeceleration = 1f + 2f / (speed + 1f);

			// Если при этом скорость превышает MaxMoveSpeed, замедление растет линейно
			// и растет дальше
			var overSpeedDeceleration = Mathf.Clamp(speed - cameraSettings.MaxMoveSpeed, 0, float.MaxValue);

			return (baseDeceleration + overSpeedDeceleration) * cameraSettings.MoveByInertiaDeceleration;
		}

		/// <summary>
		/// логика движения камеры к _targetPosition
		/// </summary>
		private void GoToTargetPosition()
		{
			var currentSpeed = (_targetPosition - (Vector2)camTransform.localPosition) / Time.deltaTime;
			_currentSpeed = speedLerp * _currentSpeed + (1f - speedLerp) * currentSpeed;

			SetTrimmedPosition(_targetPosition);
		}
	}
}
