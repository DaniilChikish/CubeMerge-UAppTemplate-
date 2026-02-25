using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Signals;
using UniRx;
using UnityEngine;

namespace UApp.Client.PlayerInput.MouseInput
{
    public partial class MouseInputController
    {
        /// <summary>
        /// Состояние зума игроком. Переходит в состояние по окончанию WaitState
        /// </summary>
        private class ZoomState : MouseBaseState
        {
            public override string Name => "ZoomState";

            public ZoomState(MouseInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.Zoom;
                controller.inputModel.ZoomDelta = 0;
                controller.inputModel.StartTouchPosition = Input.mousePosition;
                controller.inputModel.TouchPosition = Input.mousePosition;

                MessageBroker.Default.Publish(new TwoFingersDragStartSignal());

                controller.GoToState(this);
            }

            public override void Update()
            {
                if (Input.GetMouseButton(0))
                {
                    if (controller.IsZoomKeyDown)
                    {
                        var delta = (Vector2)Input.mousePosition - controller.inputModel.TouchPosition;
                        controller.inputModel.ZoomDelta = delta.y;
                        controller.inputModel.TouchPosition = Input.mousePosition;
                    }
                    else
                    {
                        MessageBroker.Default.Publish(new TwoFingersDragFinishSignal());
                        new WaitState(controller);
                    }
                }
                else
                {
                    MessageBroker.Default.Publish(new TwoFingersDragFinishSignal());
                    MessageBroker.Default.Publish(
                        new TouchFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));
                    new WaitState(controller);
                }
            }
        }
    }
}