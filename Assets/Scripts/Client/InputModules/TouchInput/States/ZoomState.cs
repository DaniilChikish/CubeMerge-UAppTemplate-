using UApp.Core.InputOutput;
using UApp.Core.InputOutput.Signals;
using UniRx;
using UnityEngine;

namespace UApp.Client.PlayerInput.TouchInput
{
    public partial class TouchInputController
    {
        /// <summary>
        /// Состояние зума игроком. Может перейти в состояние DragStartState если останется один палец, 
        /// или в состояниие WaitState, если убрать оба пальца.
        /// </summary>
        private class ZoomState : TouchBaseState
        {
            public override string Name => "ZoomState";

            public ZoomState(TouchInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.Zoom;

                MessageBroker.Default.Publish(new TwoFingersDragStartSignal());

                controller.GoToState(this);
            }

            public override void Update()
            {
                if (Input.touchCount == 1)
                {
                    MessageBroker.Default.Publish(new TwoFingersDragFinishSignal());
                    new WaitState(controller);
                }
                else if (Input.touchCount == 0)
                {
                    MessageBroker.Default.Publish(new TwoFingersDragFinishSignal());
                    new WaitState(controller);
                }
                else
                {
                    // Находим позиции первых двух тачей на прошлом кадре
                    var touch1PositionBefore = Input.touches[0].position - Input.touches[0].deltaPosition;
                    var touch2PositionBefore = Input.touches[1].position - Input.touches[1].deltaPosition;

                    // Считаем дистанцию между пальцами на прошлом и текущем кадре
                    var distanceBefore = (touch1PositionBefore - touch2PositionBefore).magnitude;
                    var distanceNow = (Input.touches[0].position - Input.touches[1].position).magnitude;

                    // Получаем ZoomDelta
                    controller.inputModel.ZoomDelta = distanceNow - distanceBefore;
                }
            }
        }
    }

}
