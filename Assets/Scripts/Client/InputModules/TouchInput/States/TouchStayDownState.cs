using UApp.Core.InputOutput;
using UnityEngine;

namespace UApp.Client.PlayerInput.TouchInput
{
    public partial class TouchInputController
    {
        /// <summary>
        /// Состояние когда есть тач, но драг не начался
        /// Оценивает смещение курсора от начальной позции при нажатии и переходит в состояние DragStartState
        /// В состояние TouchFinishState, если убрать палец
        /// Или в состояние ZoomState, если пальцев больше одного
        /// </summary>
        private class TouchStayDownState : TouchBaseState
        {
            public override string Name => "TouchStayDownState";

            public TouchStayDownState(TouchInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.TouchHold;

                controller.GoToState(this);
            }

            public override void Update()
            {
                if (Input.touchCount != 1)
                {
                    new TouchFinishState(controller);
                }
                else
                {
                    var delta = controller.inputModel.StartTouchPosition - Input.touches[0].position;

                    if (delta.magnitude / Screen.dpi > controller._distanceToStartDrag)
                        new DragStartState(controller);
                }
            }
        }
    }

}
