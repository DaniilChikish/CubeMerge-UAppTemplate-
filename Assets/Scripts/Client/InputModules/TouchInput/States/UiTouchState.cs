using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Signals;
using UniRx;
using UnityEngine;

namespace UApp.Client.PlayerInput.TouchInput
{
    public partial class TouchInputController
    {
        /// <summary>
        /// Состояние запускается когда игрок нажал на UI элемент.
        /// Записывает текущее положение пальца в _inputModel.TouchPosition.
        /// Нужен для получения актуальной позиции курсора при работе UI окон, например для перемещения камеры, когда
        /// палец находится на границе экрана.
        /// После отпускания пальца переходит в состояние WaitState.
        /// </summary>
        private class UiTouchState : TouchBaseState
        {
            public override string Name => "UiTouchState";

            public UiTouchState(TouchInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.UiTouch;
                controller.inputModel.TouchPosition = Input.touches[0].position;

                MessageBroker.Default.Publish(new UITouchStartSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));

                controller.GoToState(this);
            }

            public override void Update()
            {
                if (Input.touchCount == 0)
                {
                    MessageBroker.Default.Publish(new UITouchFinishSignal(controller.inputModel.TouchPosition, controller.inputModel.GameState));
                    new WaitState(controller);
                    return;
                }

                controller.inputModel.TouchPosition = Input.touches[0].position;
            }
        }
    }
}
