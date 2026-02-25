using System;
using System.Collections.Generic;
using UApp.Core.InputOutput.Interfaces;
using UApp.Core.InputOutput.Signals;
using UnityEngine;
using Zenject;

namespace UApp.Core.InputOutput.Behaviours
{
    /// <summary>
    /// Асбстрактный базовый класс для поведений камеры реализующий базовый функционал.
    /// Используется как интерфейс поведений камеры объявляющий свойства StopHimself и RealizeState
    /// Так же содержит свойства cameraHalfSize и zoomRatio которые использутся для расчетов между системами 
    /// исчисления экрана и карты
    /// Реализует методы TrimPosition и SetTrimmedPosition для обрезания положения камеры в соответствии с размерами карты
    /// </summary>
    [RequireComponent(typeof(Camera))]
	public abstract class BaseCameraBehaviour : MonoBehaviour
	{
		#region Static
		/// <summary>
		/// Половина размера области видимости камеры. 
		/// Эквивалент вектору на карте от центра камеры до верхнего правого угла области видимости камеры
		/// Используется для определения границ положения камеры, чтобы она не вышла за пределы карты.
		/// </summary>
		protected static Vector2 cameraHalfSize => _cameraHalfSize;
		
		/// <summary>
		/// Отношение области видимости камеры к размеру экрана
		/// Используется для расчетов между системами исчисления экрана и карты, например какое перемещение камеры соответсвует 
		/// перемещению пальца игрока на 100 пикселей. 
		/// Обеспечивает что при движении камеры палец игрока держит карту за одну и ту же точку - карта не едет 
		/// под пальцем, а закреплена за ним.
		/// </summary>
		protected static float zoomRatio => _zoomRatio;
		
		private static float _zoomRatio = 1;
		private static Vector2 _cameraHalfSize = Vector2.zero;

		/// <summary>
		/// получаем текущие данные о размере и зуме текущей камеры
		/// </summary>
		/// <returns>структура с данными <see cref="ZoomAndSizeCameraData"/></returns>
		public static ZoomAndSizeCameraData GetCurrentCameraData()
		{
			return new ZoomAndSizeCameraData { ZoomRatio = _zoomRatio, CameraHalfSize = _cameraHalfSize };
		}
		
		/// <summary>
		/// устанавливаем сохраненные данные о размере и зуме камеры
		/// </summary>
		public static void SetSavedCameraData(ZoomAndSizeCameraData data)
		{
			_zoomRatio = data.ZoomRatio;
			_cameraHalfSize = data.CameraHalfSize;
		}
		
		/// <summary>
		/// сбрасываем данные о размере и зума камеры к дефолтным значениям
		/// </summary>
		public static void ResetZoomAndSizeCameraData()
		{
			_zoomRatio = 1;
			_cameraHalfSize = Vector2.zero;
		}
		#endregion
		
		
		/// <summary>
		/// Данное абстрактное свойство возвращает единственно возможное состояние камеры, которое может реализовать
		/// данное поведение. 
		/// Используется в CameraController для проверки нужно ли включить поведение при указанном состоянии камеры.
		/// </summary>
		public abstract CameraControlLayer Layer { get; }

		protected IInputModel inputModel;
		protected new Camera camera;
		protected ICameraSettings cameraSettings;
		protected ICameraController controller;
		protected Transform camTransform;
        protected ICollection<IDisposable> _subscribtions = new List<IDisposable>();

        [Inject]
		private void Inject(IInputModel inputModel)
		{
			this.inputModel = inputModel;
		}

		public virtual void Enable()
		{
			enabled = true;
			InitSubscriptions();
		}
		protected virtual void InitSubscriptions() { }

        public virtual void Disable()
		{
			enabled = false;
			DisposeSubscriptions();
		}
        protected void DisposeSubscriptions()
        {
            foreach (var entry in _subscribtions)
            {
                entry.Dispose();
            }
            _subscribtions.Clear();
        }
        protected virtual void Awake()
		{
			camera = GetComponent<Camera>();
			controller = GetComponent<ICameraController>();
			cameraSettings = controller.CameraSettings;
			CaluclateCameraSizeCachedValues();
			camTransform = transform;
		}
		
		/// <summary>
		/// Обрезает позицию и устанавливает камеру в эту позицию
		/// </summary>
		/// <param name="position">Новая позиция камеры</param>
		protected void SetTrimmedPosition(Vector2 position)
		{
			position = TrimPosition(position);
			camTransform.localPosition = new Vector3(position.x, position.y, camTransform.localPosition.z);
		}

		/// <summary>
		/// Обрезает параметр position так, что бы камера в этой позиции не вышла за края игровой сетки с учетом добавления
		/// в верхнем краю карты небольшого смещения, для отображения паралакса для глобальной игровой карты
		/// </summary>
		/// <param name="position"></param>
		/// <returns>Возвращает обрезанную позицию с смещение в верхней части игровой сетки, для отображения паралакса</returns>
		protected Vector3 TrimPosition( Vector2 position )
		{			
			return new Vector3(
				Mathf.Clamp(position.x, 
				controller.TransitionBounds.min.x + cameraHalfSize.x + cameraSettings.OffsetMoveCameraOutBorderLeftX + (cameraHalfSize.x * 2 * (cameraSettings.CameraMarginLeft / Screen.width)), 
				controller.TransitionBounds.max.x - cameraHalfSize.x + cameraSettings.OffsetMoveCameraOutBorderRightX + (cameraHalfSize.x * 2 * (cameraSettings.CameraMarginRight / Screen.width))), 
				Mathf.Clamp(position.y, 
				controller.TransitionBounds.min.y + cameraHalfSize.y + cameraSettings.OffsetMoveCameraOutBorderDownY + (cameraHalfSize.y * 2 * (cameraSettings.CameraMarginDown / Screen.height)), 
				controller.TransitionBounds.max.y - cameraHalfSize.y + cameraSettings.OffsetMoveCameraOutBorderUpY + (cameraHalfSize.y * 2 * (cameraSettings.CameraMarginUp / Screen.height))),
				camTransform.localPosition.z);
		}
		
		protected void SetOrthographicSize(float size)
		{
			camera.orthographicSize = size;
			CaluclateCameraSizeCachedValues();
		}

		protected void CaluclateCameraSizeCachedValues()
		{
			var size = camera.orthographicSize;
			_cameraHalfSize = new Vector2(size * (Screen.width) / Screen.height, size);
			_zoomRatio = size * 2 / Screen.height;
		}
		
		public struct ZoomAndSizeCameraData
		{
			public float ZoomRatio;
			public Vector2 CameraHalfSize;
		}
		
		public override string ToString()
		{
			return $"[{GetType().Name}, Cam: {camera.gameObject.name}, settings: {cameraSettings.name} ]";
		}
	}
	public interface ICameraCommandStateBehaviour
	{
		bool Working { get; }
		CameraControlLayer Layer { get; }
		bool CanHandle(ICameraCommandSignal signal);
		void Run(ICameraCommandSignal signal, Action onExecuteFinish);
		void Disable();
    }

    public abstract class CommandStateCameraBehaviour<T> : BaseCameraBehaviour, ICameraCommandStateBehaviour where T : CameraBehaviourCommandSignal, ICameraCommandSignal
    {
        public bool Working { get; private set; }
        private Action _onDisable;

        protected T CurrentCommand { get; private set; }
		public bool CanHandle(ICameraCommandSignal signal) => signal is T;
		public void Run(ICameraCommandSignal signal, Action onDisable)
		{
			_onDisable = onDisable;
			if (signal is T command)
			{
				CurrentCommand = command;
				Enable();
				if (this.gameObject.activeInHierarchy)
				{
					Working = true;
					KillTween();
					BeginCommand();
				}
			}
		}

		protected abstract void BeginCommand();
		protected abstract void KillTween();
        protected virtual void CompleteCommand()
        {
            Working = false;
            if (CurrentCommand != null)
            {
                CurrentCommand.OnComplete?.Invoke();
            }
            CurrentCommand = null;
			Disable();
        }
        public override void Disable()
        {
			_onDisable?.Invoke();
            if (Working)
            {
                Working = false;
                KillTween();
                base.Disable();
            }
        }
    }
}
