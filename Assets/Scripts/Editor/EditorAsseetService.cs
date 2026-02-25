using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;
using UnityEditor;

namespace UApp.Editor
{
    internal class EditorAsseetService : IAssetService
    {
        public UniTask DownloadBundleAsync(IList<string> labels)
        {
            throw new NotImplementedException();
        }

        public async UniTask<T> GetAssetAsync<T>(string assetPath, Type user) where T : UnityEngine.Object
        {
            await UniTask.Yield();
            return AssetDatabase.LoadAssetAtPath<T>("Assets/AddressableAssets/" + assetPath);
        }
        public IEnumerable<T> FindAssetsByType<T>() where T : UnityEngine.Object
        {
            var guids = AssetDatabase.FindAssets($"t:{typeof(T)}");
            foreach (var t in guids)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(t);
                var asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);
                if (asset != null)
                {
                    yield return asset;
                }
            }
        }
        public async UniTask<float> GetDownloadSizeAsync(IList<string> labels)
        {
            await UniTask.Yield();
            return 0f;
        }

        public void ReleaseAllAssets(Type user)
        {
        }

        public void ReleaseAsset(string name, Type user, bool tryReleaseHandle = true)
        {
        }

        public bool TryReleaseAsset(string name, Type user, bool tryReleaseHandle = true)
        {
            return true;
        }

        public void UnloadUnusedAssets()
        {
        }

        public async UniTask PreloadAssetAsync<T>(string name, Type user) where T : UnityEngine.Object
        {
            await UniTask.Yield();
        }

        public async UniTask<bool> IsBundleDownloadedAsync(IList<string> labels)
        {
            await UniTask.Yield();
            return true;
        }

        public async UniTask DownloadBundleAsync(IList<string> labels, Action<float> onDownloadStart = null, Action<float> progressCallback = null, Action<float> downloadedBytesCallback = null)
        {
            await UniTask.Yield();
        }

        public async UniTask<IList<string>> CheckForUpdateBundlesAsync()
        {
            await UniTask.Yield();
            return new List<string>();
        }

        public async UniTask DownloadBundleUpdatesAsync(IList<string> catalogsWithUpdates, Action<float> onDownloadStart, Action<float> progressCallback, Action<float> downloadedBytesCallback)
        {
            await UniTask.Yield();
        }

        public bool ContainsKey(string key)
        {
            return true;
        }

        public bool ContainsKeys(IList<string> keys)
        {
            return true;
        }
    }
}
