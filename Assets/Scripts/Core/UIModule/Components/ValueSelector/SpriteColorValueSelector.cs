using UnityEngine;

namespace UApp.Core.UI.Components.ValueSelector
{
    /// <summary>
    /// Компонент задает спрайту выбранный в селекторе цвет
    /// </summary>
    public class SpriteColorValueSelector : CarouselValueSelectorComponent<Color>
    {
        [SerializeField] private SpriteRenderer _sprite;

        protected override void Display()
        {
            base.Display();
            _sprite.color = CurrentValue;
        }
    }
}