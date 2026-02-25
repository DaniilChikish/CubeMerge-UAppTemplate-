using UApp.Core.InputOutput.Interfaces;
using System;
using UnityEngine;

namespace UApp.Core.InputOutput.Signals
{
    /// <summary>
    /// Установить режим ввода игры или добавить указанный к уже установленным
    /// </summary>
    public class EnableGameInputStateSignal
    {
        public readonly InputGameState State;
        public readonly bool Strict;
        /// <summary>
        /// Установить режим игры
        /// </summary>
        /// <param name="state">Устанавливааемый режим</param>
        /// <param name="strict">Полностью переопределить или добавить указанный режим к уже установленным</param>
        public EnableGameInputStateSignal(InputGameState state, bool strict = false)
        {
            State = state;
            Strict = strict;
        }
    }

    /// <summary>
    /// Отключить указанный режим ввода
    /// </summary>
    public class DisableGameInputStateSignal
    {
        public readonly InputGameState State;
        public DisableGameInputStateSignal(InputGameState state)
        {
            State = state;
        }
    }
    /// <summary>
    /// Сигнал регистрации хука в инпуте
    /// </summary>
    public class AddInputHookSignal
    {
        public IInputHook Hook;
    }

    /// <summary>
    /// Сигнал удаления хука из инпута
    /// </summary>
    public class RemoveInputHookSignal
    {
        public IInputHook Hook;
    }
    public abstract class TouchSignal
    {
        public readonly InputGameState GameState;
        public readonly Vector3 Position;
        public TouchSignal(Vector3 position, InputGameState gameState)
        {
            Position = position;
            GameState = gameState;
        }
    }

    public class ClickSignal : TouchSignal
    {
        public readonly bool ClickableClicked;

        public ClickSignal(Vector3 position, InputGameState gameState, bool clickableClicked = false)
            : base(position, gameState)
        {
            ClickableClicked = clickableClicked;
        }
    }

    /// <summary>
    /// Игрок коснулся экрана
    /// </summary>
    public class TouchStartSignal : TouchSignal
    {
        public TouchStartSignal(Vector3 position, InputGameState gameState) : base(position, gameState) { }
    }
    /// <summary>
    /// Игрок закончил держать палец на месте. Или начал двигать или убрал палец
    /// </summary>
    public class HoldFinishSignal : TouchSignal
    {
        public HoldFinishSignal(Vector3 position, InputGameState gameState) : base(position, gameState) { }
    }
    /// <summary>
    /// Игрок убрал палец с экрана
    /// </summary>
    public class TouchFinishSignal : TouchSignal
    {
        public TouchFinishSignal(Vector3 position, InputGameState gameState) : base(position, gameState) { }
    }
    /// <summary>
    /// Игрок начал двигать пальцем. Еще возможен клик и удержание, он сдвинул на считанные пиксели
    /// </summary>
    public class DragStartSignal : TouchSignal
    {
        public DragStartSignal(Vector3 position, InputGameState gameState) : base(position, gameState) { }
    }
    /// <summary>
    /// Драг закончен, палец убран с экрана, об этом будет еще один сигнал.
    /// </summary>
    public class DragFinishSignal : TouchSignal
    {
        public DragFinishSignal(Vector3 position, InputGameState gameState) : base(position, gameState) { }
    }
    /// <summary>
    /// Игрок коснулся экрана в области UI
    /// </summary>
    public class UITouchStartSignal : TouchSignal
    {
        public UITouchStartSignal(Vector3 position, InputGameState gameState) : base(position, gameState) { }
    }

    /// <summary>
    /// Игрок убрал палец с экрана в области UI
    /// </summary>
    public class UITouchFinishSignal : TouchSignal
    {
        public UITouchFinishSignal(Vector3 position, InputGameState gameState) : base(position, gameState) { }
    }

    public class TwoFingersDragStartSignal { }
    public class TwoFingersDragFinishSignal { }

    /// <summary>
    /// Сигнал камере перейти в новое состояние. 
    /// Имеет ряд методов "конструкторов" для настройки желаемого состояния.
    /// Большинство состояний может быть IsForced, и только другой IsForced сигнал сможет прервать работу прошлого состояния.
    /// </summary>
    public interface ICameraCommandSignal
    { }
    public abstract class CameraBehaviourCommandSignal : ICameraCommandSignal
    {
        public float? CustomMotionTime { get; protected set; }
        public Action OnComplete { get; protected set; }
        public bool Instantly => CustomMotionTime.HasValue && CustomMotionTime.Value == 0;
        protected CameraBehaviourCommandSignal(float? duration, Action onComplete)
        {
            CustomMotionTime = duration;
            OnComplete = onComplete;
        }
    }
    public class AbortCameraBehaviourCommandSignal
    {
        public CameraControlLayer Layer { get; protected set; }
        public bool CallComplete { get; protected set; }
        public AbortCameraBehaviourCommandSignal(CameraControlLayer layer, bool callComplete = true)
        {
            Layer = layer;
            CallComplete = callComplete;
        }
    }
    public class ZoomToCommandSignal : CameraBehaviourCommandSignal
    {
        /// <summary>
        /// Должно принимать значения от 0 до 1. 0 - соответствует максимальному приближению в игре, 1 - отдалению.
        /// </summary>
        public float ZoomToValue { get; private set; }
        public ZoomToCommandSignal(float value, float? duration = null, Action onComplete = null) : base(duration, onComplete)
        {
            ZoomToValue = value;
        }
    }
    public abstract class MoveToPointCommandSignal : CameraBehaviourCommandSignal
    {
        public abstract Vector3 Position { get; }
        protected MoveToPointCommandSignal(float? duration = null, Action onComplete = null) : base(duration, onComplete)
        {
        }
    }
    public class MoveToPositionCommandSignal : MoveToPointCommandSignal
    {
        private Vector3 _position;
        public override Vector3 Position => _position;
        public MoveToPositionCommandSignal(Vector3 destination, float? duration = null, Action onComplete = null) : base(duration, onComplete)
        {
            _position = destination;
        }
    }
    public class MoveToObjectCommandSignal : MoveToPointCommandSignal
    {
        private Transform _target;
        public override Vector3 Position => _target.position;
        public MoveToObjectCommandSignal(Transform target, float? duration = null, Action onComplete = null) : base(duration, onComplete)
        {
            _target = target;
        }
    }
    public class MoveAndZoomToCommandSignal : CameraBehaviourCommandSignal
    {
        public Vector3 Position { get; private set; }
        public float ZoomToValue { get; private set; }
        protected MoveAndZoomToCommandSignal(Vector3 destination, float zoomValue, float? duration = null, Action onComplete = null) : base(duration, onComplete)
        {
            Position = destination;
            ZoomToValue = zoomValue;
        }
    }
    public class TrackObjectCommandSignal : CameraBehaviourCommandSignal
    {
        public Transform Target { get; private set; }
        public Vector3 Offset { get; private set; }
        public Vector3 Position => Target.position + Offset;

        public TrackObjectCommandSignal(Transform target) : base(null, null)
        {
            Target = target;
            Offset = Vector3.zero;
        }
        public TrackObjectCommandSignal(Transform target, Vector3 offset) : base(null, null)
        {
            Target = target;
            Offset = offset;
        }
    }
    public class UserInputLayerSetActive
    {
        public CameraControlLayer Layer { get; protected set; }
        public bool Value { get; protected set; }
        public UserInputLayerSetActive(CameraControlLayer layer, bool value)
        {
            Layer = layer;
            Value = value;
        }
    }
}
