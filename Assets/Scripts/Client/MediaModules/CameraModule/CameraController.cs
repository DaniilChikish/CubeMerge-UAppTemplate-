using System.Collections.Generic;
using System.Linq;
using UApp.Client.Media.Settings;
using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Behaviours;
using UApp.Core.InputOutput.Interfaces;
using UApp.Core.InputOutput.Signals;
using UApp.Core.Main.Interfaces;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Client.Media
{
    /// <summary>
    /// Контроллер управляющий поведениями камеры.
    /// 
    /// Для переключения режимов работы камеры подписывается на сигнал CameraBehaviourCommandSignal.
    /// Контроллер включает поведения которые соотвествуют состоянию сигнала и выключает все остальные.
    /// Если свойство сигнала IsForced == true, то соответствующее поведение камеры будет работать пока не закончит работу или 
    /// не будет вызван сигнал с IsForced == true.
    /// 
    /// Все "умные поведедения", подобные MoveToPosition, в конце своей работы переводят камеру в состояние None.
    /// Все "умные поведедения", подобные MoveToPosition, в начале своей работы вызывают сигнал CameraStartActionSignal, а в 
    /// конце после перехода в состояние None, вызывают CameraFinishActionSignal.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour, ICameraController
    {
        [SerializeField] private CameraSettings _cameraSettings;
        [SerializeField, Tooltip("При увімкненні камера автоматично замінить собою поточну")]
        private bool _autoSubstitution = true;
        public ICameraSettings CameraSettings => _cameraSettings;

        private ICamerasManager _manager;
        private List<BaseCameraBehaviour> _behaviours;
        private List<ICameraCommandStateBehaviour> _commandStates;
        private bool _isForced;
        private Camera _camera;
        private ICollection<System.IDisposable> _subscribtions = new List<System.IDisposable>();

        public Camera Camera => _camera;
        /// <summary>
        /// Границы локации
        /// </summary>
        public Bounds TransitionBounds { get; set; }

        public float NormalizedSize
        {
            get
            {
                var delta = CameraSettings.MaxCameraSize - CameraSettings.MinCameraSize;
                return (_camera.orthographicSize - CameraSettings.MinCameraSize) / delta;
            }
        }

        [Inject]
        public void Inject(ICamerasManager manager)
        {
            _manager = manager;
        }

        private void Start()
        {
            _camera = GetComponent<Camera>();
            _behaviours = new List<BaseCameraBehaviour>();
            _behaviours.AddRange(GetComponents<BaseCameraBehaviour>());
            _commandStates = new List<ICameraCommandStateBehaviour>();
            _commandStates.AddRange(GetComponents<ICameraCommandStateBehaviour>());

            if (_autoSubstitution)
                _manager.SubstituteCamera(this);
        }

        private void OnDestroy()
        {
            DisposeSubscriptions();
        }

        public void AddListeners()
        {
            MessageBroker.Default.Receive<ICameraCommandSignal>().Subscribe(OnRunCameraCommand).AddTo(_subscribtions);
            MessageBroker.Default.Receive<AbortCameraBehaviourCommandSignal>().Subscribe(OnAbortCameraCommand).AddTo(_subscribtions);
        }

        public void DisposeSubscriptions()
        {
            foreach (var entry in _subscribtions)
            {
                entry.Dispose();
            }
            _subscribtions.Clear();
        }

        private void OnRunCameraCommand(ICameraCommandSignal signal)
        {
            var executor = _commandStates.FirstOrDefault(x => x.CanHandle(signal));
            if (executor != null)
            {
                var layer = executor.Layer;
                LayerSetActive(layer, false);

                executor.Run(signal, () => LayerSetActive(layer, true));
            }
        }

        private void OnAbortCameraCommand(AbortCameraBehaviourCommandSignal signal)
        {
            var executor = _commandStates.FirstOrDefault(x => x.Working && x.Layer == signal.Layer);
            if (executor != null)
            {
                executor.Disable();
            }
        }

        private void LayerSetActive(CameraControlLayer layer, bool value)
        {
            foreach (var behaviour in _behaviours)
            {
                if (behaviour.Layer.Contains(layer))
                {
                    if (value)
                    {
                        behaviour.Enable();
                    }
                    else
                    {
                        behaviour.Disable();
                    }
                }
            }
        }

        /// <summary>
        /// Возвращает позицию фокуса паралакса камеры
        /// Положение фокуса относительно вьюпорта камеры соотносится так же как позиция камеры относительно границ карты.
        /// Таким образом перемещая камеру к правой гренице карты, фокус смещается к правой границе вьюпорта камеры.
        /// </summary>
        /// <returns></returns>
        public Vector3 GetCameraParalaxFocus()
        {
            var Normalizer = -TransitionBounds.min;
            var pos = transform.position;
            var relatedX = (pos.x + Normalizer.x) / (TransitionBounds.max.x - TransitionBounds.min.x) - 0.5f;
            var relatedY = (pos.y + Normalizer.y) / (TransitionBounds.max.y - TransitionBounds.min.y) - 0.5f;
            var orthographicHalfWidth = _camera.orthographicSize * _camera.aspect;
            var shift = new Vector3(orthographicHalfWidth * relatedX, _camera.orthographicSize * relatedY, 0);
            return pos + shift;
        }
    }
}