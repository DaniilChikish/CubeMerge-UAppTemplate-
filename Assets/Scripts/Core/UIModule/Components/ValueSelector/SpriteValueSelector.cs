using UnityEngine;

namespace UApp.Core.UI.Components.ValueSelector
{
    /// <summary>
    /// Компонент задает спрайт рендереру выбранный в селекторе спрайт
    /// </summary>
    public class SpriteValueSelector : CarouselValueSelectorComponent<Sprite>
    {
        [SerializeField] private SpriteRenderer _renderer;

        protected override void Display()
        {
            base.Display();
            _renderer.sprite = CurrentValue;
        }
    }
}