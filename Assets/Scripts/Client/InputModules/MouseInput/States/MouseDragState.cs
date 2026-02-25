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
        /// Состояние Drag мышью, может перейти в состояние MouseDragFinishState
        /// </summary>
        private class MouseDragState : MouseBaseState
        {
            public override string Name => "MouseDragState";

            public MouseDragState(MouseInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.Drag;

                controller.GoToState(this);
            }

            public override void Update()
            {
                if (controller.IsZoomKeyDown)
                {
                    new MouseDragFinishState(controller);
                    return;
                }

                controller.inputModel.DragFrameDelta = (Vector2)Input.mousePosition - controller.inputModel.TouchPosition;
                controller.inputModel.TouchPosition = Input.mousePosition;
                controller.inputModel.DragDelta = controller.inputModel.TouchPosition - controller.inputModel.StartTouchPosition;

                if (controller.inputModel.LastMouseDownInputHandler is IDragable draggable)
                    draggable.OnDrag();

                if (controller.inputModel.DragDelta.magnitude / Screen.dpi >= controller._distanceToStopClick)
                {
                    MessageBroker.Default.Publish(
                        new HoldFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));
                }

                if (Input.GetMouseButtonUp(0))
                {
                    new MouseDragFinishState(controller);
                }
            }
        }
    }
}