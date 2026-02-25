using Cysharp.Threading.Tasks;
using UApp.Core.Main.Utility;
using UApp.Core.Services.Assets;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Zenject;

namespace UApp.Core.UI.Windows.Components
{
    [RequireComponent(typeof(Image))]
    [DisallowMultipleComponent]
    public class UiAtlasTextureLoader : BaseGraphicLoader
    {
        [Inject] private ISpriteAtlasProvider _spriteProvider;

        public Image image;
        public string atlasName = "ui_icons";

        public override UniTask LoadAsync()
        {
            SetupTexture(_spriteProvider.GetSprite(spriteKey, atlasName));
            return UniTask.NextFrame();
        }

        public override void Unload()
        {
        }

        protected override void SetupTexture(Sprite sprite)
        {
            image.sprite = sprite;
        }
    }
#if UNITY_EDITOR
    [CustomEditor(typeof(UiAtlasTextureLoader))]
    public class UiAtlasTextureLoaderEditor : Editor
    {
        private UiAtlasTextureLoader _loader;

        private void OnEnable()
        {
            _loader = (UiAtlasTextureLoader)target;

            if (_loader.image == null)
                _loader.image = _loader.gameObject.GetComponent<Image>();

            if (string.IsNullOrEmpty(_loader.spriteKey) && _loader.image.sprite != null)
            {
                _loader.spriteKey = _loader.image.sprite.name;
            }

            if (!Application.isPlaying && _loader.image != null && _loader.image.sprite == null)
            {
                Addressables.LoadAssetAsync<Sprite>(_loader.spriteKey).Completed += handle =>
                {
                    _loader.image.sprite = Instantiate(handle.Result);
                };
            }
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            if (GUILayout.Button(new GUIContent("Nulify", "Set sprite to null")))
                _loader.image.sprite = null;
            if (Application.isPlaying && GUILayout.Button(new GUIContent("Load", "Try load asset")))
                _loader.LoadAsync().Forget();
        }
    }
#endif
}
