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
        /// Состояние окончания драга. Отрабатывает логику и переходит в состояние WaitState
        /// </summary>
        private class MouseDragFinishState : MouseBaseState
        {
            public override string Name => "MouseDragFinishState";

            public MouseDragFinishState(MouseInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.DragFinish;

                controller.inputModel.DragFrameDelta = Vector2.zero;
                controller.inputModel.DragDelta = Vector2.zero;

                MessageBroker.Default.Publish(
                    new DragFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));
                MessageBroker.Default.Publish(
                    new TouchFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));

                if (controller.inputModel.LastMouseDownInputHandler is IDragable &&
                    ((MonoBehaviour)controller.inputModel.LastMouseDownInputHandler) != null)
                {
                    (controller.inputModel.LastMouseDownInputHandler as IDragable).OnFinishDrag();
                }

                var delta = controller.inputModel.StartTouchPosition - (Vector2)Input.mousePosition;

                if (delta.magnitude / Screen.dpi < controller._distanceToStopClick)
                {
                    if (Time.unscaledTime < controller._pointerDownTime + controller._clickTimout)
                    {
                        MessageBroker.Default.Publish(
                        new ClickSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));

                        if (controller.inputModel.LastMouseDownInputHandler is IClickable)
                            (controller.inputModel.LastMouseDownInputHandler as IClickable).OnClick();
                    }
                    else
                    {
                        MessageBroker.Default.Publish(
                            new HoldFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));
                    }
                }

                new WaitState(controller);
            }

            public override void Update()
            {
            }
        }
    }
}