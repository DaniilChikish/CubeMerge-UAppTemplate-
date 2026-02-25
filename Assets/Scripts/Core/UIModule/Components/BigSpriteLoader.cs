using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UApp.Core.Main.Utility;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace UApp.Client.Utility
{
    /// <summary>
    /// Компонент для загрузки больших спрайтов через аддрессаблы
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [DisallowMultipleComponent]
    public class BigSpriteLoader : AdressablesGraphicLoader
    {
        public SpriteRenderer image;

        protected override void SetupTexture(Sprite sprite)
        {
            image.sprite = sprite;
        }
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(BigSpriteLoader))]
    public class BigSpriteLoaderEditor : Editor
    {
        private BigSpriteLoader _loader;

        private void OnEnable()
        {
            _loader = (BigSpriteLoader)target;

            if (_loader.image == null)
                _loader.image = _loader.gameObject.GetComponent<SpriteRenderer>();

            if (string.IsNullOrEmpty(_loader.spriteKey) && _loader.image.sprite != null)
            {
                _loader.spriteKey = $"Sprites/{_loader.image.sprite.name}";
            }

            if (!string.IsNullOrEmpty(_loader.spriteKey) && !Application.isPlaying && _loader.image != null && _loader.image.sprite == null)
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