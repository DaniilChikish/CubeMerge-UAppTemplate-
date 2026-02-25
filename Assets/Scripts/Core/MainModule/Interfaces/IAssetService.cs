using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Object = UnityEngine.Object;

namespace UApp.Core.Main.Interfaces
{
    public interface IAssetService
    {
        bool ContainsKey(string key);
        bool ContainsKeys(IList<string> keys);
        UniTask<T> GetAssetAsync<T>(string name, Type user) where T : Object;
        UniTask PreloadAssetAsync<T>(string name, Type user) where T : Object;
        void ReleaseAsset(string name, Type user, bool tryReleaseHandle = true);
        bool TryReleaseAsset(string name, Type user, bool tryReleaseHandle = true);
        void ReleaseAllAssets(Type user);
        void UnloadUnusedAssets();
        UniTask<bool> IsBundleDownloadedAsync(IList<string> labels);
        UniTask<float> GetDownloadSizeAsync(IList<string> label);
        UniTask DownloadBundleAsync(IList<string> label);
        UniTask DownloadBundleAsync(IList<string> label,
            Action<float> onDownloadStart = null,
            Action<float> progressCallback = null,
            Action<float> downloadedBytesCallback = null);
        UniTask<IList<string>> CheckForUpdateBundlesAsync();
        UniTask DownloadBundleUpdatesAsync(IList<string> catalogsWithUpdates,
            Action<float> onDownloadStart,
            Action<float> progressCallback,
            Action<float> downloadedBytesCallback);
    }
}