using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Signals;
using UniRx;
using UnityEngine;

namespace UApp.Client.PlayerInput.MouseInput
{
    public partial class MouseInputController
    {
        /// <summary>
        /// Состояние запускается когда игрок нажал на UI элемент.
        /// Записывает текущее положение мыши в _inputModel.TouchPosition.
        /// Нужен для получения актуальной позиции курсора при работе UI окон, например для перемещения камеры, когда
        /// курсор находится на границе экрана.
        /// После отпускания кнопки переходит в состояние WaitState.
        /// </summary>
        private class UiMouseHoldState : MouseBaseState
        {

            public override string Name => "UiMouseHoldState";

            public UiMouseHoldState(MouseInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.UiTouch;
                controller.inputModel.TouchPosition = Input.mousePosition;

                MessageBroker.Default.Publish(new UITouchStartSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));

                controller.GoToState(this);
            }

            public override void Update()
            {
                if (!Input.GetMouseButton(0))
                {
                    MessageBroker.Default.Publish(new UITouchFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));
                    new WaitState(controller);
                    return;
                }

                controller.inputModel.TouchPosition = Input.mousePosition;
            }
        }
    }
}
