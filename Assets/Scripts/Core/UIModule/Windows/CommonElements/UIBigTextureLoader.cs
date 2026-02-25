using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using UApp.Core.Main.Utility;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Компонент для загрузки больших спрайтов через аддрессаблы
    /// </summary>
    [RequireComponent(typeof(Image))]
    [DisallowMultipleComponent]
    public class UIBigTextureLoader : AdressablesGraphicLoader
    {
        public Image image;

        protected override void SetupTexture(Sprite sprite)
        {
            image.sprite = sprite;
        }
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(UIBigTextureLoader))]
    public class BigSpriteLoaderEditor : Editor
    {
        private UIBigTextureLoader _loader;

        private void OnEnable()
        {
            _loader = (UIBigTextureLoader) target;

            if (_loader.image == null)
                _loader.image = _loader.gameObject.GetComponent<Image>();

            if (string.IsNullOrEmpty(_loader.spriteKey) && _loader.image != null && _loader.image.sprite != null)
            {
                _loader.spriteKey = $"Sprites/{_loader.image.sprite.name}";

                if (!Application.isPlaying)
                {
                    Addressables.LoadAssetAsync<Sprite>(_loader.spriteKey).Completed += handle =>
                    {
                        _loader.image.sprite = Instantiate(handle.Result);
                    };
                }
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