using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    // Кнопка, создаваемая при туториале над областью, на которую указывает фокус
    // Событие OnSelected вызывается когда наводим на подсвеченную область в случае
    // если нужен не клик на подсвеченную область, а например свайп по посдвеченным элементам 
    public class SelectableButton : Button, IPointerEnterHandler
    {
        public event Action OnSelected;

        public override void OnPointerDown(PointerEventData eventData) => OnSelected?.Invoke();
        public override void OnPointerEnter(PointerEventData eventData) => OnSelected?.Invoke();
    }
}
