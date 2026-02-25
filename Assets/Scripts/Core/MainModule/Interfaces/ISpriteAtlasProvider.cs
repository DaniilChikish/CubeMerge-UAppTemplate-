using UApp.Core.Main.Interfaces;
using UnityEngine;

namespace UApp.Core.Services.Assets
{
    public interface ISpriteAtlasProvider : IAsyncBootable
    {
        Sprite GetSprite(string name, string type);
        bool TryGetSprite(string name, string type, out Sprite sprite);
        Sprite GetDefaultNoneSprite();
        Sprite GetItemIcon(string entity);
        Sprite GetUnitIcon(string entity);
        Sprite GetPlayerAvatar(string avatar);
    }
}
