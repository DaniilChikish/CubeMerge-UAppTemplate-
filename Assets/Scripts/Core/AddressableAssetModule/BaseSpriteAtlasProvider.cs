using Cysharp.Threading.Tasks;
using UApp.Core.Main;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.U2D;

namespace UApp.Core.Services.Assets
{
    /// <summary>
    /// Загружает на старте все атласы помеченные в адресеблах лейблом "SpriteAtlas"
    /// При подгрузке спрайта бежит по всем атласам, пока не найдет нужный спрайт.
    /// </summary>
    public abstract class BaseSpriteAtlasProvider : BaseAsyncBootable, ISpriteAtlasProvider, IDisposable
    {

        /// <summary>
        /// Типы атласов
        /// </summary>
        private readonly Dictionary<string, List<SpriteAtlas>> _atlases = new Dictionary<string, List<SpriteAtlas>>();

        private Sprite _noneIcon;

        protected abstract List<string> AtlasesTypes { get; }
        protected abstract string SpriteAtlasTag {  get; }
        protected abstract string NoneIconName { get; }

        public BaseSpriteAtlasProvider() : base()
        {
        }

        public bool IsNoneSprite(Sprite noneSprite)
        {
            return noneSprite == _noneIcon;
        }

        /// <summary>
        /// Узнает сначала все адреса по лейблу SpriteAtlas.
        /// Потом все их затягивает в память.
        /// </summary>
        /// <returns></returns>
        public override async UniTask InitializeAsync()
        {
            foreach (var type in AtlasesTypes)
            {
                var locations = await Addressables.LoadResourceLocationsAsync(new List<string> { SpriteAtlasTag, type },
                    Addressables.MergeMode.Intersection, typeof(SpriteAtlas));
                
                foreach (var location in locations)
                {
                    Addressables.LoadAssetAsync<SpriteAtlas>(location).Completed += atlasHandle =>
                    {
                        if (!_atlases.ContainsKey(type))
                            _atlases.Add(type, new List<SpriteAtlas>());
                        _atlases[type].Add(atlasHandle.Result);
                        var sprite = atlasHandle.Result.GetSprite(NoneIconName);
                        if (sprite != null)
                            _noneIcon = sprite;
                    };
                }
            }
        }

        /// <summary>
        /// Вытаскивает спрайт по его имени из атласов конкретных типов.
        /// Доступные типы смотры в <see cref="BaseSpriteAtlasProvider.AtlasesTypes"/>
        /// </summary>
        /// <param name="name">Имя файла</param>
        /// <param name="type">Тип атласа</param>
        /// <returns></returns>
        public Sprite GetSprite(string name, string type)
        {  
            if (TryGetSprite(name, type, out Sprite sprite))
            {
                return sprite;
            }
            else
            {
                return _noneIcon;
            }
        }

        public bool TryGetSprite(string name, string type, out Sprite sprite)
        {
            sprite = null;
            if (string.IsNullOrWhiteSpace(name))
            {
                LogWarning("Request sprite with empty name");
                return false;
            }
            
            if (!_atlases.ContainsKey(type))
            {
                LogError(
                    $"Atlas with type '{type}' not found. Available atlas types: {string.Join(", ", _atlases.Keys)}");
                return false;
            }

            foreach (var atlas in _atlases[type])
            {
                sprite = atlas.GetSprite(name);
                if (sprite != null)
                {
                    return true;
                }
            }

            LogWarning($"Sprite {name} didn't find in any atlases with type {type}");
            return false;
        }

        public Sprite GetDefaultNoneSprite()
        {
            return _noneIcon;
        }

        public abstract Sprite GetItemIcon(string entity);
        public abstract Sprite GetUnitIcon(string entity);
        public abstract Sprite GetPlayerAvatar(string avatar);
    }
}