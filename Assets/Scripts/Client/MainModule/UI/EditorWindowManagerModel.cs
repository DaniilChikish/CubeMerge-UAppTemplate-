using System.IO;
using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using UApp.Core.UI.Windows;
using UnityEditor;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace UApp.Client.UI.Windows
{
    public class EditorWindowManagerModel : WindowManagerModel
    {
        public override void ReleaseWindowInstance(string windowName)
        {
            if (!WindowInstances.ContainsKey(windowName))
                return;

            Object.Destroy(WindowInstances[windowName].gameObject);
            WindowInstances.Remove(windowName);
        }
        
        protected override async UniTask<GameObject> GetWindowPrefab(string windowName)
        {
#if UNITY_EDITOR
            var path = Path.Combine("Assets", "EnixanEngineSubmodule", "Constructor", "EditorWindows", "Prefabs",
                $"{windowName}.prefab");

            var window = (GameObject)AssetDatabase.LoadAssetAtPath(path, typeof(GameObject));

            if (window != null)
                return window;

#endif

            return await base.GetWindowPrefab(windowName);
        }

        public EditorWindowManagerModel(DiContainer diContainer, IAssetService assetService) : base(diContainer, assetService)
        {
        }
    }
}