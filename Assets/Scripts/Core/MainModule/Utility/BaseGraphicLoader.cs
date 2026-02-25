using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using System;
using UnityEngine;
using Zenject;

namespace UApp.Core.Main.Utility
{
    public abstract class BaseGraphicLoader : MonoBehaviour
    {

        public string spriteKey;

        protected bool _loaded;

        public void SetSpriteKey(string spriteKey, bool isAutoLoad = true)
        {
            if (this.spriteKey == spriteKey)
                return;

            this.spriteKey = spriteKey;
            _loaded = false;

            if (isAutoLoad)
                LoadAsync().Forget();
        }
        public abstract UniTask LoadAsync();
        public abstract void Unload();
        protected abstract void SetupTexture(Sprite sprite);
    }

    public abstract class AdressablesGraphicLoader : BaseGraphicLoader
    {
        [Inject] private IAssetService _assetService;

        /// <summary>
        /// Загрузить и установить спрайт
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public override async UniTask LoadAsync()
        {
            if (_loaded)
            {
                Debug.LogWarning("Загружаем уже загруженую графику");
                await UniTask.Yield();
            }
            else
            {
                var sprite = await _assetService.GetAssetAsync<Sprite>(spriteKey, GetType());

                _loaded = sprite != null;
                SetupTexture(sprite);
            }
        }


        /// <summary>
        /// Выгрузить спрайт
        /// </summary>
        public override void Unload()
        {
            if (!_loaded)
                return;

            SetupTexture(null);
            _assetService.ReleaseAsset(spriteKey, GetType());
            _loaded = false;
        }
    }
}
