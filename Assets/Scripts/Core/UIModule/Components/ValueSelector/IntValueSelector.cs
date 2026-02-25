using System;
using TMPro;
using UnityEngine;

namespace UApp.Core.UI.Components.ValueSelector
{
    /// <summary>
    /// Компонент выводит в текстовое поле выбранное в селекторе значение
    /// </summary>
    public class IntValueSelector : CarouselValueSelectorComponent<int>
    {
        [SerializeField] private TextMeshProUGUI _field;

        public void InitValues(Vector2Int range, Action<int, int> valueChangedCallback, int index = 0)
        {
            if(range.y <= range.x)
                return;

            var values = GetValuesFromVector(range);
            base.InitValues(values, valueChangedCallback, index);
        }
        
        public void InitValues(Vector2Int range, int index = 0)
        {
            if(range.y <= range.x)
                return;
            
            var values = GetValuesFromVector(range);
            base.InitValues(values, index);
        }

        private int[] GetValuesFromVector(Vector2Int range)
        {
            var values = new int[range.y - range.x + 1];
            for (int i = 0, j = range.x; j <= range.y; j++, i++)
                values[i] = range.x++;
            return values;
        }
        
        protected override void Display()
        {
            _field.text = CurrentValue.ToString();
        }
    }
}