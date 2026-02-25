using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Interfaces;
using UApp.Core.InputOutput.Signals;
using UniRx;
using UnityEngine;

namespace UApp.Client.PlayerInput.MouseInput
{
    public partial class MouseInputController
    {
        /// <summary>
        /// Состояние нажатия на кнопку мыши. Отрабатывает логику и переходит в состояние MouseStayDownState
        /// Засекает таймер для подсчета времени до клика.
        /// Делает рейкаст из позиции курсора и для объекта под курсором реализующего ITouchable вызыывавет OnTouchDown()
        /// </summary>
        private class MouseDownState : MouseBaseState
        {

            public override string Name => "MouseDownState";

            public MouseDownState(MouseInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.TouchDown;

                controller.inputModel.StartTouchPosition = Input.mousePosition;
                controller.inputModel.TouchPosition = Input.mousePosition;

                var worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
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

                // Проверка, можно ли кликнуть на карту или по текущему юниту?
                if ( !IsValid() )
                {
                    new WaitState(controller);
                    return;
                }

                if (lowestInputHandler is ITouchable)
                    (lowestInputHandler as ITouchable).OnTouchDown();

                controller._pointerDownTime = Time.unscaledTime;

                MessageBroker.Default.Publish(new TouchStartSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));

                new MouseStayDownState(controller);
            }

            public override void Update()
            {
            }
        }
    }
}