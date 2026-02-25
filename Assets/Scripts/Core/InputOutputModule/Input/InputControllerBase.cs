using UApp.Core.InputOutput.Interfaces;
using UApp.Core.InputOutput.Signals;
using UApp.Core.Main.Signals;
using UApp.Core.MainModule.Invoker;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Core.InputOutput
{
    /// <summary>
    /// Базовый Контроллер реализующий шаблон Состояние и отвечающий за пользовательский ввод в игре. 
    /// 
	/// В игре есть две класса реализующих данный. Один отвечает за ввод мышкой ы Unity, второй касания на моб. устройствах.
    /// Экземпляры данных класов висят на ProjectContext. 
    /// Так как выжить должен только один - на Awake оба класса оценивают - нужны ли они на этом устройсте. 
    /// Ненужный удаляется.
    /// Оставшийся выключается на Start() и ждет полной загрузки игры (GameStartedSignal).
    /// 
	/// Важная особенность всех состояний, предполагается что переход в состояние может осуществляться только внутри
	/// конструктора этого состояния. Если есть необходимость перейти в новое состояние, достаточно создать экземпляр этого состояния.
    /// </summary>
    public abstract class InputControllerBase : MonoBehaviour
    {
        /// <summary>
        /// Distance in inch
        /// </summary>
        [Tooltip("Distance in inch")]
        [SerializeField] protected float _distanceToStartDrag = 0.01f;
        [Tooltip("Distance in inch")]
        // Мы хотим, чтобы малейшее движение курсора по экрану начинало движение камеры, но с другой стороны, хотим
        // чтобы движение курсора (особенно плавающее положение пальца на экране) не мешала срабатывания Клика.
        // Потому вводится эта переменная. Драг начинается при превышении дистанции по сравнению с переменной выше.
        // И если во время драга, палец не вышел за пределы дистанции ниже, и соблюдено временное условие Клика, он будет вызван.
        [SerializeField] protected float _distanceToStopClick = 0.15f;
        [SerializeField] protected float _clickTimout = 0.2f;

        protected InputModel inputModel;

        protected float _pointerDownTime = 0;
        protected BaseState _currentState = null;

        protected List<IInputHook> Hooks = new List<IInputHook>();

        protected abstract bool IsActual { get; }

        [Inject]
        private void Inject(InputModel inputModel)
        {
            this.inputModel = inputModel;
        }

        protected abstract void GoToStartState();

        private void Awake()
        {
            if (!IsActual)
                Destroy(this);
        }

        private void Start()
        {
            enabled = false;

            MessageBroker.Default.Receive<EnableGameInputStateSignal>().Subscribe(OnEnableGameStateSignal).AddTo(this);
            MessageBroker.Default.Receive<DisableGameInputStateSignal>().Subscribe(OnDisableGameStateSignal).AddTo(this);
            MessageBroker.Default.Receive<GameStartedSignal>().Subscribe(OnGameLoadHandler).AddTo(this);
            MessageBroker.Default.Receive<AddInputHookSignal>().Subscribe(OnAddInputHookHandler).AddTo(this);
            MessageBroker.Default.Receive<RemoveInputHookSignal>().Subscribe(OnRemoveInputHookHandler).AddTo(this);
        }

        private void OnGameLoadHandler(GameStartedSignal signal)
        {
            GoToStartState();
            enabled = true;
        }

        protected void Update()
        {
            _currentState.Update();
        }

        protected void GoToState(BaseState state)
        {
            _currentState = state;
        }

        /// <summary>
        /// Обработка сигнала на включение флагов состояния ввода
        /// </summary>
        /// <param name="signal"></param>
        private void OnEnableGameStateSignal(EnableGameInputStateSignal signal)
        {
            if (signal.Strict)
            {
                //переопределяет флаги тем что передано в сигнале
                inputModel.GameState = signal.State;
            }
            else
            {
                //добавляет к установленным флагам те что переданы в сигнале
                if (!inputModel.GameState.HasFlag(signal.State))
                    inputModel.GameState += (int)signal.State;
            }
        }

        /// <summary>
        /// Обработка сигнала на выключение флага состояния ввода
        /// </summary>
        /// <param name="signal"></param>
        private void OnDisableGameStateSignal(DisableGameInputStateSignal signal)
        {
            if (inputModel.GameState.HasFlag(signal.State))
                inputModel.GameState -= (int)signal.State;
        }

        /// <summary>
        /// Базовое класс для состояний MouseInputController.
        /// Важная особенность всех состояний, предполагается что переход в состояние может осуществляться только внутри
        /// конструктора этого состояния. Если есть необходимость перейти в новое состояние, достатосно создать экземпляр этого состояния
        /// </summary>
        public abstract class BaseState
        {
            public abstract string Name { get; }
            public abstract void Update();
        }

        /// <summary>
        /// Добавить в фильтр кликов новый hook
        /// </summary>
        /// <param name="signal"></param>
        private void OnAddInputHookHandler(AddInputHookSignal signal)
        {
            foreach (IInputHook hook in Hooks) {
                if (hook.HashCodeKey == signal.Hook.HashCodeKey) {
                    Debug.LogError("InputControllerBase :: OnAddInputHookHandler() I can't add new hook, because InputControllerBase already has current hook");
                    return;    
                }
            }
            
            Hooks.Add(signal.Hook);
        }

        private void OnRemoveInputHookHandler(RemoveInputHookSignal signal)
        {
            foreach (IInputHook hook in Hooks)
            {
                if ( hook.HashCodeKey == signal.Hook.HashCodeKey )
                {
                    Hooks.Remove(hook);
                    return;    
                }
            }
        }
    }
}