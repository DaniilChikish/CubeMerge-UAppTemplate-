using UApp.Core.InputOutput;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UApp.Client.PlayerInput.MouseInput
{
    public partial class MouseInputController
    {
        /// <summary>
        /// Состояние ожидания пользовательского ввода. Переходит в состояния MouseDownState, ZoomState и UiMouseHoldState
        /// </summary>
        private class WaitState : MouseBaseState
        {

            public override string Name => "WaitState";

            public WaitState(MouseInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.Wait;

                controller.inputModel.LastMouseDownInputHandler = null;
                controller.GoToState(this);
            }

            public override void Update()
            {
                if (Input.GetMouseButtonDown(0))
                {
                    if (EventSystem.current.IsPointerOverGameObject())
                    {
                        // Игрок нажал на UI
                        new UiMouseHoldState(controller);
                    }
                    else if (controller.IsZoomKeyDown)
                    {
                        // Игрок управляет зуумом камеры
                        new ZoomState(controller);
                    }
                    else
                    {
                        // Игрок нажал на карту или на юнита на карте 
                        new MouseDownState(controller);
                    }
                }
            }
        }
    }
}