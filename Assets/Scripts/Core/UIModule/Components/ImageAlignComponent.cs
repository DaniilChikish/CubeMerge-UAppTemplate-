using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Работу этого скрипта можно сравнить с тем как выравнивается текст внутри своего ректа.
    /// только мы за границу берем rect родителя и устанавливаем видимую часть спрайта в точку <see cref="TextAnchor"/> 
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class ImageAlignComponent : MonoBehaviour
    {
        private Image _image;

        public Image Image
        {
            get
            {
                if (_image == null)
                {
                    _image = GetComponent<Image>();
                }

                return _image;
            }
        }

        public void Align(TextAnchor imageAlignment)
        {
            var alignmentPoint = imageAlignment switch
            {
                TextAnchor.UpperLeft => new Vector2(0, 1),
                TextAnchor.UpperCenter => new Vector2(.5f, 1),
                TextAnchor.UpperRight => new Vector2(1, 1),
                TextAnchor.MiddleLeft => new Vector2(0, .5f),
                TextAnchor.MiddleCenter => new Vector2(.5f, .5f),
                TextAnchor.MiddleRight => new Vector2(1, .5f),
                TextAnchor.LowerLeft => new Vector2(0, 0),
                TextAnchor.LowerCenter => new Vector2(.5f, 0),
                TextAnchor.LowerRight => new Vector2(1, 0),
                _ => throw new ArgumentOutOfRangeException(nameof(imageAlignment), imageAlignment, null)
            };

            Align(alignmentPoint);
        }

        public void Align(Vector2 alignmentPoint)
        {
            var sprite = Image.sprite;
            if (sprite == null)
                return;

            var padding = DataUtility.GetPadding(sprite);

            var x = padding.x / sprite.rect.width;
            var y = padding.y / sprite.rect.height;
            var z = padding.z / sprite.rect.width;
            var w = padding.w / sprite.rect.height;

            var pivotX = Mathf.Lerp(x, 0, alignmentPoint.x) + Mathf.Lerp(0, 1 - z, alignmentPoint.x);
            var pivotY = Mathf.Lerp(y, 0, alignmentPoint.y) + Mathf.Lerp(0, 1 - w, alignmentPoint.y);

            var rectTransform = Image.rectTransform;

            rectTransform.pivot = new Vector2(pivotX, pivotY);

            rectTransform.anchorMin = new Vector2(alignmentPoint.x, alignmentPoint.y);
            rectTransform.anchorMax = new Vector2(alignmentPoint.x, alignmentPoint.y);

            rectTransform.anchoredPosition = Vector3.zero;
        }
    }
}