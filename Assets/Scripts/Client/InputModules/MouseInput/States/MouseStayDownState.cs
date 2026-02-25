using UApp.Core.InputOutput;
using UnityEngine;

namespace UApp.Client.PlayerInput.MouseInput
{
    public partial class MouseInputController
    {
        /// <summary>
        /// Состояние когда кнопка мыши нажата, но драг не начался
        /// Оценивает смещение курсора от начальной позции при нажатии и переходит в состояние MouseDragStartState
        /// Или в состояние MouseUpState, если отпустить кнопку
        /// </summary>
        private class MouseStayDownState : MouseBaseState
        {

            public override string Name => "MouseStayDownState";

            public MouseStayDownState(MouseInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.TouchHold;

                controller.GoToState(this);
            }

            public override void Update()
            {
                if (!Input.GetMouseButton(0))
                {
                    new MouseUpState(controller);
                }
                else
                {
                    if (controller.IsZoomKeyDown)
                    {
                        new ZoomState(controller);
                    }
                    else
                    {
                        var delta = controller.inputModel.StartTouchPosition - (Vector2)Input.mousePosition;

                        if (delta.magnitude / Screen.dpi > controller._distanceToStartDrag)
                            new MouseDragStartState(controller);
                    }
                }
            }
        }
    }
}