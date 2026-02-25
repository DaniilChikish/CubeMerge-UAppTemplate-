using UApp.Core.InputOutput.Interfaces;

namespace UApp.Client.PlayerInput.TouchInput
{
    public partial class TouchInputController
    {
        /// <summary>
        /// Базовое класс для состояний TouchInputController.
        /// Важная особенность всех состояний, предполагается что переход в состояние может осуществляться только внутри
        /// конструктора этого состояния. Если есть необходимость перейти в новое состояние, достатосно создать экземпляр этого состояния
        /// </summary>
        private abstract class TouchBaseState : BaseState
        {
            protected TouchInputController controller;
            public TouchBaseState(TouchInputController controller)
            {
                this.controller = controller;
            }


            /// <summary>
            /// Метод для проверки валидности состояния инпута. Если метод возвращает false, 
            /// то состояние дальше не передается.true Например, таким образом можно заблокировать передачу клика юниту.
            /// </summary>
            /// <returns>true, если состояние инпута валидно</returns>
            public bool IsValid()
            {
                if (controller.Hooks.Count > 0)    // при клике, есть фильтры, которые могут запретить клик
                {
                    bool hasForbidden = false;    // будет истина, если будет фильтр, который запрещает клик
                    bool hasAllow = false;        // будет истина, если будет фильтр, который разрешает клик
                    
                    // Перебираем все фильтры
                    for (var i = 0; i < controller.Hooks.Count; i++)
                    {
                        var hook = controller.Hooks[i];
                        if (hook.IsValid(this, (controller.inputModel.LastMouseDownInputHandler as IInputHandler))) {
                            hasAllow = true;
                        }
                        else {
                            hasForbidden = true;
                        }
                    }

                    if (!hasAllow && hasForbidden)
                    {
                        // Нет фильтров, которые разрешают клик, но есть фильтр, который запрещает клик
                        return false;    // запретить клик
                    }
                }
                
                return true;    // можно кликнуть по юниту
            }
            
        }
        
    }

}
