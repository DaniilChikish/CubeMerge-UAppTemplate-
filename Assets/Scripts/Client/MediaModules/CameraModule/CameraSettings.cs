using NaughtyAttributes;
using UApp.Core.InputOutput.Interfaces;
using UnityEngine;

namespace UApp.Client.Media.Settings
{
    /// <summary>
    /// Настройки параметров камеры
    /// </summary>
    [CreateAssetMenu(fileName = "New CameraSettings", menuName = "CameraSettings", order = 0)]
    public class CameraSettings : ScriptableObject, ICameraSettings
    {
	    [SerializeField] private string _id;

	    [SerializeField] private bool _useTargetLayer;
	    [SerializeField] [ShowIf(nameof(_useTargetLayer))] [Layer] 
	    private int _targetLayer;

		[Header("Zoom boundary values")]
		[SerializeField, Tooltip("Отдаление камеры (orthographicSize)")]
		private float _defaultCameraSize = 7f;
        [SerializeField, Tooltip("Максимальное отдаление камеры (orthographicSize)")] 
		private float _maxCameraSize = 20;
		[SerializeField, Tooltip("Максимальное отдаление камеры (orthographicSize) которое может получить игрока пока зумит камеру")] 
		private float _maxElasticCameraSize = 23;
		[SerializeField, Tooltip("Минимальное отдаление камеры (orthographicSize)")] 
		private float _minCameraSize = 5;
		[SerializeField, Tooltip("Минимальное отдаление камеры (orthographicSize) которое может получить игрока пока зумит камеру")] 
		private float _minElasticCameraSize = 4;

		[Header("Player move")]
		[SerializeField, Tooltip("Будет ли каменра двигаться по инерции, или будет моментально останавливаться.")]
		private bool _isIntertiaMoveAvailable = true;

		[Header("Player zoom")]
		[SerializeField, Tooltip("Коефициент дял ускорения смены зума (orthographicSize) камеры")] 
		private float _zoomLerpMultiplier = 9;

		[Header("Zoom to value")]
		[SerializeField, Tooltip("Время для Твина за которое будет достигнут целевой зум")] 
		private float _timeToSetZoom = 1;

		[Header("Track border")]
		[SerializeField, Tooltip("Дистанция в дюймах до края экрана, после которого начнется движение камеры")] 
		float _borderDistance = 50;
		[SerializeField, Tooltip("Скорость движения камеры когда курсор возле гранци экрана")]
		float _moveSpeed = 20;

		[Header("Move to position")]
		[SerializeField, Tooltip("Максимальное время для Твина за которое будет достигнуто целевое положение")] 
		float _maxTimeToMoveToPosition = 2;
		[SerializeField, Tooltip("Расстояние при котором время движения камеры к позиции будет максимальным")]
		private float _maxTimeMoveToPositionDistance = 7;
			
		[Header("Player camera move")]
		[SerializeField, Tooltip("Замедление движения камеры по инерции")] 
		private float _moveByInertiaDeceleration = 2;
		[SerializeField, Tooltip("Максимальная скорость движения камеры игроком")]
		private float _maxMoveSpeed = 7;

		[Header("Move camera out border (unit)")]
		[SerializeField, Tooltip("Смещение границы перемещение камеры за край слева от игровой сетки")] 
		private float _offsetMoveCameraOutBorderLeftX  = 0;
		[SerializeField, Tooltip("Смещение границы перемещение камеры за край справа от игровой сетки")] 
		private float _offsetMoveCameraOutBorderRightX = 0;
		[SerializeField, Tooltip("Смещение границы перемещение камеры за край выше от игровой сетки")] 
		private float _offsetMoveCameraOutBorderUpY    = 0;
		[SerializeField, Tooltip("Смещение границы перемещение камеры за край ниже от игровой сетки")] 
		private float _offsetMoveCameraOutBorderDownY  = 0;

		[Header("Camera viewport margin (px)")]
		[SerializeField, Tooltip("Отступ вьюпорта камеры от экрана слева")]
		private float _cameraMarginLeft = 0;
		[SerializeField, Tooltip("Отступ вьюпорта камеры от экрана справа")]
		private float _cameraMarginRight = 0;
		[SerializeField, Tooltip("Отступ вьюпорта камеры от экрана сверху")]
		private float _cameraMarginUp = 0;
		[SerializeField, Tooltip("Отступ вьюпорта камеры от экрана снизу")]
		private float _cameraMarginDown = 0;

		[Header("Move to object")]
		[SerializeField, Tooltip("Время на протяжении которого камера продолжает ускоряться")]
		private float _speedUpTime = 0.5f;
		[SerializeField, Tooltip("Максимальная скорость до которой разгонтися камера")]
		private float _maxSpeed = 30;

		public string Id => _id;
		public int TargetLayer => _targetLayer;

		public float DefaultCameraSize => _defaultCameraSize;

        public float MaxCameraSize => _maxCameraSize;
		public float MaxElasticCameraSize => _maxElasticCameraSize;
		public float MinCameraSize => _minCameraSize;
		public float MinElasticCameraSize => _minElasticCameraSize;
		public float ZoomLerpMultiplier => _zoomLerpMultiplier;
		public float TimeToSetZoom => _timeToSetZoom;
		public float BorderDistance => _borderDistance;
		public float MoveSpeed => _moveSpeed;
		public float MoveByInertiaDeceleration => _moveByInertiaDeceleration;
		public float MaxMoveSpeed => _maxMoveSpeed;

		public float MaxSpeedOnMoveToObject => _maxSpeed;
		public float SpeedUpTimeOnMoveToObject => _speedUpTime;

		public float OffsetMoveCameraOutBorderLeftX => _offsetMoveCameraOutBorderLeftX;
		public float OffsetMoveCameraOutBorderRightX => _offsetMoveCameraOutBorderRightX;
		public float OffsetMoveCameraOutBorderUpY => _offsetMoveCameraOutBorderUpY;
		public float OffsetMoveCameraOutBorderDownY => _offsetMoveCameraOutBorderDownY;

		public float CameraMarginLeft => _cameraMarginLeft;
		public float CameraMarginRight => _cameraMarginRight;
		public float CameraMarginUp => _cameraMarginUp;
		public float CameraMarginDown => _cameraMarginDown;
		public bool IsIntertiaMoveAvailable => _isIntertiaMoveAvailable;

		public float GetTimeToMoveToPosition(float distance)
        {
			return Mathf.Clamp01(distance / _maxTimeMoveToPositionDistance) * _maxTimeToMoveToPosition;
        }
	}
}