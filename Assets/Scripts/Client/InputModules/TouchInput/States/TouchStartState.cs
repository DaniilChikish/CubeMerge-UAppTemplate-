using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Interfaces;
using UApp.Core.InputOutput.Signals;
using UniRx;
using UnityEngine;

namespace UApp.Client.PlayerInput.TouchInput
{
    public partial class TouchInputController
    {
        /// <summary>
        /// Состояние начаал тача. Отрабатывает логику и переходит в состояние TouchStayDownState.
        /// Засекает таймер для подсчета времени до клика.
        /// Делает рейкаст из позиции курсора и для объекта под курсором реализующего ITouchable вызыывавет OnTouchDown()
        /// </summary>
        private class TouchStartState : TouchBaseState
        {
            public override string Name => "TouchStartState";

            public TouchStartState(TouchInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.TouchDown;

                controller.inputModel.StartTouchPosition = Input.mousePosition;
                controller.inputModel.TouchPosition = Input.mousePosition;

                var worldPoint = Camera.main.ScreenToWorldPoint(Input.touches[0].position);
                var hitColliders = Physics2D.OverlapPointAll(worldPoint);

                IInputHandler lowestInputHandler = null;
                var lowestY = float.MaxValue;

                foreach (var collider in hitColliders)
                {
                    var inputHandler = collider.GetComponent<IInputHandler>();
                    if (inputHandler == null)
                        continue;

                    var colliderY = inputHandler.GetY();
                    if (colliderY > lowestY)
                        continue;

                    lowestInputHandler = inputHandler;
                    lowestY = colliderY;
                }

                controller.inputModel.LastMouseDownInputHandler = lowestInputHandler;

                // Проверка, можно ли тапнуть на карту или по текущему юниту?
                if ( !IsValid() )
                {
                    new WaitState(controller);
                    return;
                }
                
                if (lowestInputHandler is ITouchable)
                    (lowestInputHandler as ITouchable).OnTouchDown();

                controller._pointerDownTime = Time.unscaledTime;

                MessageBroker.Default.Publish(new TouchStartSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));

                new TouchStayDownState(controller);
            }

            public override void Update()
            {
            }
        }
    }

}
