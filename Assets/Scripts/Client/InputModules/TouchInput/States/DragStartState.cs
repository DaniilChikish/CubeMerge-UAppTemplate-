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
        /// Состояние начатия драга. Отрабатывает необходимую логику и переходит в состояние DragState
        /// </summary>
        private class DragStartState : TouchBaseState
        {
            public override string Name => "DragStartState";

            public DragStartState(TouchInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.DragStart;

                controller.inputModel.TouchPosition = Input.touches[0].position;
                controller.inputModel.DragDelta = controller.inputModel.TouchPosition - controller.inputModel.StartTouchPosition;
                controller.inputModel.DragFrameDelta = controller.inputModel.DragDelta;

                MessageBroker.Default.Publish(new DragStartSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));

                if (controller.inputModel.LastMouseDownInputHandler is IDragable &&
                    ((MonoBehaviour)controller.inputModel.LastMouseDownInputHandler) != null)
                {
                    (controller.inputModel.LastMouseDownInputHandler as IDragable).OnStartDrag();
                }

                new DragState(controller);
            }

            public override void Update()
            {

            }
        }
    }

}
