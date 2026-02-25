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
        /// Состояние отрабатывает логику поднятия кнопки мыши и переходит в состояние WaitState
        /// Если палец не удерживается слишком долго, испускает сигнал ClickSignal, а также если объект под курсором
        /// реализует IClickable, вызывает OnClick().
        /// </summary>
        private class MouseUpState : MouseBaseState
        {
            public override string Name => "MouseUpState";

            public MouseUpState(MouseInputController controller) : base(controller)
            {
                var input = controller.inputModel;
                input.InputState = InputState.TouchFinish;

                if (Time.unscaledTime < controller._pointerDownTime + controller._clickTimout)
                {
                    IClickable clickable = null;
                    if (input.LastMouseDownInputHandler is IClickable c)
                        clickable = c;

                    MessageBroker.Default.Publish(new ClickSignal(input.TouchPosition, input.GameState, clickable != null));
                    clickable?.OnClick();
                }
                else
                {
                    MessageBroker.Default.Publish(new HoldFinishSignal(input.TouchPosition, input.GameState));
                }

                MessageBroker.Default.Publish(new TouchFinishSignal(input.TouchPosition, input.GameState));

                new WaitState(controller);
            }

            public override void Update()
            {

            }
        }
    }
}