using System.Collections.Generic;
using UApp.Core.Services.Assets;
using UnityEngine;

namespace UApp.Client.Providers
{
    public class SpriteAssetProvider : BaseSpriteAtlasProvider
    {
        private readonly List<string> _atlasesTypes = new List<string> { "units", "items", "ui_icons" };
        protected override List<string> AtlasesTypes => _atlasesTypes;
        protected override string SpriteAtlasTag => "SpriteAtlas";
        protected override string NoneIconName => "none";

        public override Sprite GetItemIcon(string entity)
        {
            return GetSprite(entity, "items");
        }
        public override Sprite GetUnitIcon(string entity)
        {
            return GetSprite(entity, "units");
        } 
        public override Sprite GetPlayerAvatar(string avatar)
        {
            return GetSprite(avatar, "ui_icons");
        }
    }
    public enum SpriteAtlasTag { units, items, ui_icons }
}
