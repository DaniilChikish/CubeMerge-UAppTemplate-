using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Компонент обесцвечивает все компоненты Image в иерархии, включая свой gameobject
    /// </summary>
    public class GrayscaleImagesComponent : BaseGrayscaleComponent
    {
        private Image[] _images;
        private Material _grayscaleMaterial;

        private void Awake()
        {
            _grayscaleMaterial = Resources.Load<Material>("Materials/Grayscale_Normal");
            _images = GetComponentsInChildren<Image>(true);
        }

        public override void ApplyGrayscale()
        {
            foreach (var image in _images)
                image.material = _grayscaleMaterial;
        }
        
        public override void CancelGrayscale()
        {
            foreach (var image in _images)
                image.material = null;
        }
    }
}