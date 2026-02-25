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
        /// Состояние отрабатывает логику поднятия gfkmwf и переходит в состояние WaitState
        /// Если палец не удерживается слишком долго, испускает сигнал ClickSignal, а также если объект под курсором
        /// реализует IClickable, вызывает OnClick().
        /// </summary>
        private class TouchFinishState : TouchBaseState
        {
            public override string Name => "TouchFinishState";

            public TouchFinishState(TouchInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.TouchFinish;

                if (Input.touchCount > 1)
                {
                    MessageBroker.Default.Publish(
                        new HoldFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));
                    MessageBroker.Default.Publish(
                        new TouchFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));

                    new ZoomState(controller);
                    return;
                }

                if (Time.unscaledTime < controller._pointerDownTime + controller._clickTimout)
                {
                    IClickable clickable = null;
                    if (controller.inputModel.LastMouseDownInputHandler is IClickable c)
                        clickable = c;
                    
                    MessageBroker.Default.Publish(new ClickSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState, clickable != null));
                    clickable?.OnClick();
                }
                else
                {
                    MessageBroker.Default.Publish(
                        new HoldFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));
                }

                MessageBroker.Default.Publish(
                        new TouchFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));

                new WaitState(controller);
            }

            public override void Update()
            {

            }
        }
    }

}
