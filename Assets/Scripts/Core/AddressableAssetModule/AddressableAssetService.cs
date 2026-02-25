using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using Zenject;
using Object = UnityEngine.Object;

namespace UApp.Core.Services.Assets
{
    /// <summary>
    /// Сервис, который помогает работать с ассетами, получаемыми с аддрессаблов.
    /// Юзер - это любой класс, который использует ассет.
    /// Цикл работы такой. Юзер запрашивает ассет и передает свой тип, чтобы запомнить, кто юзает этот ассет.
    /// Когда юзер прекратил исползовать ассет, он сообщает сервису через метод <see cref="ReleaseAsset"/>, что больше не использует его.
    /// Параметром в этот метод можно передать выгрузить этот ассет из памяти сразу либо сервис выгрузит его при <see cref="UnloadUnusedAssets"/>
    /// Цикл работы с префабами такой: юзер запрашивает у сервиса префаб и дальше с ним работает (инстантиирует сколько надо копий)
    /// перед тем как юзер вызовет <see cref="ReleaseAsset"/> он обьязан удалить все инстансы префаба
    /// </summary>
    public class AddressableAssetService : IAssetService
    {
        [Inject] private IWrappedLogger _logger;
        private readonly AssetModel _assetModel = new AssetModel();

        private readonly List<string> _lockGetAsset = new List<string>();

        public bool ContainsKey(string key)
        {
            bool keyExists = false;

            foreach (var locator in Addressables.ResourceLocators)
            {
                if (locator.Locate(key, typeof(object), out IList<IResourceLocation> locations))
                {
                    keyExists = true;
                    break;
                }
            }
            return keyExists;
        }

        public bool ContainsKeys(IList<string> keys)
        {
            foreach(var key in keys)
            {
                if (!ContainsKey(key))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Получить ассет из аддрессаблов
        /// </summary>
        /// <param name="name">Имя ассета</param>
        /// <param name="user">Тип того, кто запрашивает ассет</param>
        /// <typeparam name="T">Тип запрашиваемого ассета</typeparam>
        /// <returns>Запрашиваемый ассет</returns>
        public async UniTask<T> GetAssetAsync<T>(string name, Type user) where T : Object
        {
            //если запросили одновременно один и тот же ассет то загружаем его один раз и отдаем 2 раза один и тот же ассет
            if (_lockGetAsset.Contains(name))
                await UniTask.WaitWhile(() => _lockGetAsset.Contains(name));

            //отдаем уже загруженый ассет
            if (_assetModel.ContainsAsset(name))
            {
                var savedHandle = _assetModel.GetAssetHandle(name);
                _assetModel.AddAssetUser(name, user);
                return savedHandle.Result as T;
            }
            return await LoadAsset<T>(name, user);
        }
        public async UniTask PreloadAssetAsync<T>(string name, Type user) where T : Object
        {
            //ассет в процессе загрузки или уже загружен
            if (_lockGetAsset.Contains(name) || _assetModel.ContainsAsset(name))
            {
                await UniTask.Yield();
            }
            else
            {
                await LoadAsset<T>(name, user);
            }
        }
        private async UniTask<T> LoadAsset<T>(string name, Type user) where T : Object
        {
            _lockGetAsset.Add(name);

            AsyncOperationHandle<T> handle;
            try
            {
                handle = Addressables.LoadAssetAsync<T>(name);
                await handle;
            }
            catch (Exception e)
            {
                _logger.LogError($"AddressableAssetService", $"Fail to load asset {name}, {typeof(T)} due Exception {e}");
                return null;
            }
            finally
            {
                _lockGetAsset.Remove(name);
            }

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                _logger.LogError($"AddressableAssetService", $"Fail to load asset {name}, {typeof(T)}");
                return null;
            }

            _assetModel.AddAsset(name, handle, user);
            return handle.Result;
        }

        /// <summary>
        /// Сообщаем сервису, что прекратили использовать ассет.
        /// </summary>
        /// <param name="name">Имя ассета</param>
        /// <param name="user">Тип того кто освободил ассет</param>
        /// <param name="tryReleaseHandle">Ели это был последний пользователь то выгрузить ассет из памяти</param>
        public void ReleaseAsset(string name, Type user, bool tryReleaseHandle = true)
        {
            if (!_assetModel.ContainsAsset(name) || !_assetModel.ContainsAssetUser(name, user))
            {
                _logger.LogError($"AddressableAssetService", $"Fail to load asset {name}, user {user}");
                return;
            }

            var removeLastUser = _assetModel.RemoveAssetUser(name, user);

            if (removeLastUser && tryReleaseHandle)
            {
                var handle = _assetModel.GetAssetHandle(name);
                Addressables.Release(handle);
                _assetModel.RemoveAssetData(name);
            }
        }

        public bool TryReleaseAsset(string name, Type user, bool tryReleaseHandle = true)
        {
            if (_assetModel.ContainsAsset(name) && _assetModel.ContainsAssetUser(name, user))
            {
                ReleaseAsset(name, user, tryReleaseHandle);
                return true;
            }
            else
                return false;
        }

        public void ReleaseAllAssets(Type user)
        {
            foreach (var entry in _assetModel.GetKeys())
            {
                if (_assetModel.ContainsAssetUser(entry, user))
                    TryReleaseAsset(entry, user);
            }
        }

        /// <summary>
        /// Выгружаем все неиспользуемые ассеты.
        /// Если прекращали пользоватся ассетами без выгрузки из памяти
        /// </summary>
        public void UnloadUnusedAssets()
        {
            foreach (var handle in _assetModel.GetAssetHandleWithoutInstances())
            {
                Addressables.Release(handle);
            }

            _assetModel.RemoveDataWithoutUser();
        }
        /// <summary>
        /// Метод для перевірки, чи завантажений бандл
        /// </summary>
        /// <param name="labels"></param>
        /// <returns></returns>
        public async UniTask<bool> IsBundleDownloadedAsync(IList<string> labels)
        {
            // Отримуємо розмір завантаження для вказаної мітки
            AsyncOperationHandle<long> downloadSizeHandle = Addressables.GetDownloadSizeAsync(labels);
            await downloadSizeHandle.Task;

            if (downloadSizeHandle.Status == AsyncOperationStatus.Succeeded)
            {
                long downloadSize = downloadSizeHandle.Result;

                // Якщо розмір завантаження 0, то бандл вже завантажений
                if (downloadSize == 0)
                {
                    _logger.Log($"AddressableAssetService", $"Bundles {StringConcat(labels)} is downloaded.");
                    return true;
                }
                else
                {
                    _logger.Log($"AddressableAssetService", $"Bundles {StringConcat(labels)} is not downloaded yet. Download size: {downloadSize} bytes.");
                    return false;
                }
            }
            else
            {
                _logger.LogError($"AddressableAssetService", $"Error checking download size for labels: {StringConcat(labels)}");
                return false;
            }
        }
        /// <summary>
        /// Простий метод завантаження бандлів за міткою
        /// </summary>
        /// <param name="labels"></param>
        /// <returns></returns>
        public async UniTask DownloadBundleAsync(IList<string> labels)
        {
            var handle = Addressables.DownloadDependenciesAsync(labels);
            await handle;
        }

        public async UniTask<float> GetDownloadSizeAsync(IList<string> labels)
        {
            var handle = Addressables.GetDownloadSizeAsync(labels);
            await handle;
            return handle.Result;
        }
        /// <summary>
        /// Метод для завантаження бандлів за міткою з колбеком для прогресу
        /// </summary>
        /// <param name="labels"></param>
        /// <param name="onDownloadStart"></param>
        /// <param name="progressCallback"></param>
        /// <param name="downloadedBytesCallback"></param>
        /// <returns></returns>
        public async UniTask DownloadBundleAsync(IList<string> labels,
            Action<float> onDownloadStart = null,
            Action<float> progressCallback = null,
            Action<float> downloadedBytesCallback = null)
        {
            // Отримати розмір завантаження для вказаної мітки
            AsyncOperationHandle<long> downloadSizeHandle = Addressables.GetDownloadSizeAsync(labels);
            await downloadSizeHandle.Task;

            if (downloadSizeHandle.Status == AsyncOperationStatus.Succeeded)
            {
                float totalSize = downloadSizeHandle.Result; // Загальний розмір для завантаження
                float downloadedSize = 0f; // Поки що немає завантажених даних
                    onDownloadStart?.Invoke(totalSize);

                // Завантажити залежності
                AsyncOperationHandle handle = Addressables.DownloadDependenciesAsync(labels, Addressables.MergeMode.Union);

                while (!handle.IsDone)
                {
                    // Оновлення прогресу
                    progressCallback?.Invoke(handle.PercentComplete);

                    // Оновлення обсягу завантажених даних
                    downloadedSize = totalSize * handle.PercentComplete; // Оцінка завантаженого розміру
                    downloadedBytesCallback?.Invoke(downloadedSize);

                    await UniTask.WaitForSeconds(3);
                }

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    _logger.Log($"AddressableAssetService", $"Successfully downloaded dependencies for labels: {StringConcat(labels)}");
                }
                else
                {
                    _logger.LogError($"AddressableAssetService", $"Error downloading dependencies for label: {StringConcat(labels)}");
                }

                // Завжди звільняти ресурси після завершення
                Addressables.Release(handle);
            }
            else
            {
                _logger.LogError($"AddressableAssetService", $"Error getting download size for label: {StringConcat(labels)}");
            }

            // Завжди звільняти ресурси після завершення
            Addressables.Release(downloadSizeHandle);
        }


        /// <summary>
        /// Асинхронна функція для перевірки кешованих бандлів на оновлення
        /// </summary>
        /// <returns></returns>
        public async UniTask<IList<string>> CheckForUpdateBundlesAsync()
        {
            // Перевірка наявності оновлень каталогу
            AsyncOperationHandle<List<string>> checkForUpdatesHandle = Addressables.CheckForCatalogUpdates();
            await checkForUpdatesHandle; // Очікуємо на завершення

            if (checkForUpdatesHandle.Status == AsyncOperationStatus.Succeeded)
            {
                return checkForUpdatesHandle.Result;
            }
            else
            {
                _logger.LogError($"AddressableAssetService", "Error checking for catalog updates.");
                return null;
            }
        }

        /// <summary>
        /// Асинхронна функція для оновлення кешованих бандлів
        /// </summary>
        /// <param name="catalogsWithUpdates"></param>
        /// <param name="onDownloadStart"></param>
        /// <param name="progressCallback"></param>
        /// <param name="downloadedBytesCallback"></param>
        /// <returns></returns>
        public async UniTask DownloadBundleUpdatesAsync(IList<string> catalogsWithUpdates,
            Action<float> onDownloadStart,
            Action<float> progressCallback,
            Action<float> downloadedBytesCallback)
        {
            // Завантажити нові каталоги
            AsyncOperationHandle updateHandle = Addressables.UpdateCatalogs(catalogsWithUpdates);

            // Отримання загального розміру для завантаження
            AsyncOperationHandle<long> downloadSizeHandle = Addressables.GetDownloadSizeAsync(catalogsWithUpdates);
            await downloadSizeHandle.Task;

            if (downloadSizeHandle.Status == AsyncOperationStatus.Succeeded)
            {
                float totalSize = downloadSizeHandle.Result; // Отримуємо загальний розмір завантаження
                onDownloadStart?.Invoke(totalSize);
                float downloadedSize = 0f; // Поки що немає завантажених даних

                while (!updateHandle.IsDone)
                {
                    // Відстеження прогресу
                    progressCallback?.Invoke(updateHandle.PercentComplete);

                    // Відстеження обсягу даних
                    downloadedSize = totalSize * updateHandle.PercentComplete; // Оцінка завантаженого розміру
                    downloadedBytesCallback?.Invoke(downloadedSize);

                    await UniTask.WaitForSeconds(3); // Очікуємо на завершення
                }

                if (updateHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    _logger.Log($"AddressableAssetService", "Catalogs updated successfully.");
                    // Тепер можна завантажувати нові бандли при необхідності
                }
                else
                {
                    _logger.LogError($"AddressableAssetService", "Error updating catalogs.");
                }
            }
            else
            {
                _logger.LogError($"AddressableAssetService", "Error getting download size.");
            }

            // Завжди звільняти ресурси після завершення
            Addressables.Release(downloadSizeHandle);
            Addressables.Release(updateHandle);
        }

        private string StringConcat(IList <string> values)
        {
            var s = new StringBuilder();
            foreach (var value in values)
            {
                s.Append(value);
                s.Append(' ');
            }
            return s.ToString();
        }
    }
}
