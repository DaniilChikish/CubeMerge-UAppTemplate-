using TMPro;
using UnityEngine;

namespace UApp.Core.UI.Components.ValueSelector
{
    /// <summary>
    /// Компонент выводит в текстовое поле выбранное в селекторе строковое значение
    /// </summary>
    public class StringValueSelector : CarouselValueSelectorComponent<string>
    {
        [SerializeField] private TextMeshProUGUI _field;

        protected override void Display()
        {
             _field.text = CurrentValue;
        }
    }
}