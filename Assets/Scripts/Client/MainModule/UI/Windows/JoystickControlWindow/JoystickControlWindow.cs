using UApp.Client.Signals;
using UApp.Core.InputOutput;
using UApp.Core.Main.Signals;
using UApp.Core.MainModule.Invoker;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Client.UI.Windows
{
    public class JoystickMoveSignal
    {
        public Vector3 Direction;
        public float Factor;
    }

    public class JoystickDropSignal
    {
    }

    public class JoystickControlWindow : MonoBehaviour
    {
        public static string JoystickControlToggleDataKey => "";
        public static bool IsJoystickEnabled => PlayerPrefs.HasKey(JoystickControlToggleDataKey);

        [SerializeField] bool _isFloating;
        [SerializeField] private Canvas _canvas;
        [SerializeField] private Transform _joystickView;
        [SerializeField] private Transform _joystickViewBorder;
        [SerializeField] private float _innerDistance = 100f;

        private IInputModel _inputModel;
        private bool _isDragging = false;
        private readonly JoystickMoveSignal _signal = new JoystickMoveSignal();
        private bool _isEnabled;
        private Vector3 _targetDirection;
        private float _targetFactor;
        private bool _lastState;

        [Inject]
        private void Inject(InputModel inputModel)
        {
            _inputModel = inputModel;

            _isEnabled = IsJoystickEnabled;
            MessageBroker.Default.Receive<JoystickToggleSignal>().Subscribe(OnJoystickToggleSignal);
            MessageBroker.Default.Receive<GameEventSignal>().Subscribe(OnGameEvent).AddTo(this);
        }

        private void OnGameEvent(GameEventSignal signal)
        {
            if(signal.Eventname == GameEventName.BattleStarted)
            {
                _isEnabled = _lastState;

            }

            if (signal.Eventname == GameEventName.BattleClosed)
            {
                _lastState = _isEnabled;
                _isEnabled = false;   
            }
        }

        private void OnJoystickToggleSignal(JoystickToggleSignal signal)
        {
            _isEnabled = signal.State;
        }

        private void Start()
        {
            HideJoystick();
        }

        private void HideJoystick()
        {
            _joystickView.gameObject.SetActive(false);
            _joystickViewBorder.gameObject.SetActive(false);
        }

        private void ShowJoystick()
        {
            _joystickView.position = _inputModel.TouchPosition;
            _joystickView.gameObject.SetActive(true);

            _joystickViewBorder.position = _inputModel.TouchPosition;
            _joystickViewBorder.gameObject.SetActive(true);
        }

        private void CalculatePositions(out Vector3 diff, out Vector3 direction, out float distance)
        {
            diff = _joystickView.position - _joystickViewBorder.position;
            direction = diff.normalized;
            distance = diff.magnitude;
        }

        private void Update()
        {
            if (!_isEnabled)
            {
                if (_isDragging)
                {
                    HideJoystick();
                    _isDragging = false;

                    MessageBroker.Default.Publish(new JoystickDropSignal());
                }

                return;
            }

            if (_inputModel.InputState == InputState.Drag)
            {
                if (!_isDragging)
                {
                    ShowJoystick();
                    _isDragging = true;
                }

                var limit = _innerDistance * _canvas.scaleFactor;
                var stickPosition = Vector3.zero;

                if (_isFloating)
                {
                    stickPosition = Vector2.Lerp(_joystickView.position, _inputModel.TouchPosition, 50 * Time.deltaTime);
                }
                else
                {
                    var d = (Vector3)_inputModel.TouchPosition - _joystickViewBorder.position;
                    var x = Vector3.ClampMagnitude(d, limit);

                    stickPosition = Vector2.Lerp(_joystickView.position, _joystickViewBorder.position + x, 50 * Time.deltaTime);
                }

                _joystickView.position = stickPosition;

                CalculatePositions(out var diff, out var direction, out var distance);

                if (_isFloating)
                {
                    if (distance > limit)
                    {
                        _joystickViewBorder.position = _joystickView.position - _canvas.scaleFactor * _innerDistance * direction;
                    }
                }

                _targetDirection = direction;
                _targetFactor = Mathf.Clamp(distance / limit, 0f, 1f);
            }
            else
            {
                if (_isDragging)
                {
                    HideJoystick();

                    _targetDirection = Vector3.zero;
                    _targetFactor = 0f;

                    _isDragging = false;
                    MessageBroker.Default.Publish(new JoystickDropSignal());
                }
            }


            _signal.Direction = Vector3.Lerp(_signal.Direction, _targetDirection, 10 * Time.deltaTime);
            _signal.Factor = Mathf.Lerp(_signal.Factor, _targetFactor, 10 * Time.deltaTime);

            if (_signal.Factor > 0.1f)
            {
                MessageBroker.Default.Publish(_signal);
            }
        }
    }
}
