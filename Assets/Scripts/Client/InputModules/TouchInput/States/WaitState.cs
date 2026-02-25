using UApp.Core.InputOutput;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UApp.Client.PlayerInput.TouchInput
{
    public partial class TouchInputController
    {
        /// <summary>
        /// Состояние ожидания пользовательского ввода. Переходит в состояния TouchStartState, ZoomState и UiTouchState
        /// </summary>
        private class WaitState : TouchBaseState
        {
            public override string Name => "WaitState";

            public WaitState(TouchInputController controller) :
                base(controller)
            {
                controller.inputModel.InputState = InputState.Wait;

                controller.inputModel.LastMouseDownInputHandler = null;
                controller.GoToState(this);
            }

            public override void Update()
            {
                if (Input.touchCount == 1 && Input.touches[0].phase == TouchPhase.Began)
                {
                    if (!EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
                        new TouchStartState(controller);
                    else
                        new UiTouchState(controller);
                }
                else if (Input.touchCount > 1)
                {
                    foreach (var t in Input.touches)
                    {
                        if (EventSystem.current.IsPointerOverGameObject(t.fingerId))
                        {
                            new UiTouchState(controller);
                            return;
                        }
                    }
                    
                    new ZoomState(controller);
                }
            }
        }
    }

}
