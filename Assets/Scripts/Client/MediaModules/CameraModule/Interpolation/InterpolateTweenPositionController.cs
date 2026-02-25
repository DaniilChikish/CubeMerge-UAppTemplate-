using DG.Tweening;
using UnityEngine;

namespace UApp.Client.Media.Interpolation
{
    /// <summary>
    /// Класс реализовывает интерфейс для интерполяции перемещения по позиции через Tween и DOMove
    /// </summary>
    [System.Serializable]
	public class InterpolateTweenPositionController : IInterpolatePositionController
	{
		[SerializeField] private InterpolationParams _currentInterParams = new InterpolationParams(0.3f);

		private Tween _bodyTween;
		private Transform _currentTransform;
		private Vector3? _lastTargetPosition;

		public void Dispose()
        {
			_bodyTween.Kill();
			_lastTargetPosition = null;
		}

		public void CallInterpolate(Vector3 setPosition)
        {
			Vector3 newTargetPosition = GetTargetVectorWithFilters(_currentTransform.position, setPosition, _currentInterParams.AxisesFilter);

			if (newTargetPosition == _lastTargetPosition)
                return;

			_lastTargetPosition = newTargetPosition;

			_bodyTween = _currentTransform.DOMove((Vector3)_lastTargetPosition, _currentInterParams.Duration).SetEase(_currentInterParams.AnimCurve);
		}

		public void SetTransformOfMoving(Transform setTransform)
		{
			_currentTransform = setTransform;
		}

		public void SetInterpolationParams(InterpolationParams interParams)
        {
			_currentInterParams = interParams;
        }

        /// <summary>
        /// Фильтрует вектор по осям, значение "0" – обозначает что ось будет игнорироваться
        /// </summary>
        private Vector3 GetTargetVectorWithFilters(Vector3 _current, Vector3 _target, Vector3 _filterAxises)
        {
            if (_filterAxises.x == 0)
                _target.x = _current.x;

            if (_filterAxises.y == 0)
                _target.y = _current.y;

            if (_filterAxises.z == 0)
                _target.z = _current.z;

            return _target;
        }
    }
}