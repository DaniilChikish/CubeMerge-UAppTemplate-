using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components.ValueSelector
{
    /// <summary>
    /// Компонент задает объекту Image выбранный в селекторе спрайт
    /// </summary>
    public class ImageValueSelector : CarouselValueSelectorComponent<Sprite>
    {
        [SerializeField] private Image _image;
        
        protected override void Awake()
        {
            base.Awake();
            _image.enabled = false;
        }

        protected override void Display()
        {
            base.Display();
            
            if(!_image.enabled)
                _image.enabled = true;
            
            _image.sprite = CurrentValue;
        }
    }
}