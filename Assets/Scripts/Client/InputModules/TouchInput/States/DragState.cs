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
        /// Состояние Drag, может перейти в состояние DragFinishState или ZoomState
        /// </summary>
        private class DragState : TouchBaseState
        {
            public override string Name => "DragState";

            public DragState(TouchInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.Drag;

                controller.GoToState(this);
            }

            public override void Update()
            {
                if (Input.touchCount == 1)
                {
                    controller.inputModel.DragFrameDelta = Input.touches[0].deltaPosition;
                    controller.inputModel.TouchPosition = Input.touches[0].position;
                    controller.inputModel.DragDelta = controller.inputModel.TouchPosition - controller.inputModel.StartTouchPosition;

                    if (controller.inputModel.LastMouseDownInputHandler is IDragable &&
                        ((MonoBehaviour)controller.inputModel.LastMouseDownInputHandler) != null)
                    {
                        (controller.inputModel.LastMouseDownInputHandler as IDragable).OnDrag();
                    }

                    if (controller.inputModel.DragDelta.magnitude / Screen.dpi >= controller._distanceToStopClick)
                    {
                        MessageBroker.Default.Publish(
                            new HoldFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));
                    }
                }
                else if (Input.touchCount == 0)
                {
                    new DragFinishState(controller);
                }
                else
                {
                    // Отрабатываем окончание DragFinishState
                    new DragFinishState(controller);

                    //И переходим в ZoomState
                    new ZoomState(controller);
                }
            }
        }
    }
}
