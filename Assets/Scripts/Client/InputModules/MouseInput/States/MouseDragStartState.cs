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
        /// Состояние начатия драга. Отрабатывает необходимую логику и переходит в состояние MouseDragState
        /// </summary>
        private class MouseDragStartState : MouseBaseState
        {
            public override string Name => "MouseDragStartState";

            public MouseDragStartState(MouseInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.DragStart;

                controller.inputModel.TouchPosition = Input.mousePosition;
                controller.inputModel.DragDelta = controller.inputModel.TouchPosition - controller.inputModel.StartTouchPosition;
                controller.inputModel.DragFrameDelta = controller.inputModel.DragDelta;

                MessageBroker.Default.Publish(new DragStartSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));

                if (controller.inputModel.LastMouseDownInputHandler is IDragable draggable)
                {
                    if (IsValid())
                        draggable.OnStartDrag();
                }

                if (IsValid())
                {
                    new MouseDragState(controller);
                }
                else
                {
                    new WaitState(controller);
                }
            }

            public override void Update()
            {

            }
        }
    }
}