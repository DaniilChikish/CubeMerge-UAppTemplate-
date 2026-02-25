using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.Main.Interfaces
{
    public interface ISetSpriteImageable
    {
        public void SetSprite(Sprite sprite);
        public Image GetImage();
        public void SetContainerImageActive(bool active);
    }
}