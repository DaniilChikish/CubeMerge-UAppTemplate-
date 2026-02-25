using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using UnityEngine;
using Zenject;

namespace UApp.Core.Services.Assets
{
	/// <summary>
	/// Класс расширяющий базовый функционал пула объектов - экземпляры создаются заранее, на этапе инициализации.
	/// Данный класс имеет метод <see cref="Initialize"/>. При вызове будут инстанциированы экземпляры для каждого переданного идентификатора.
	/// Есть возможность при инициализации создавать несколько экземпляров для каждого идентификатора.
	/// </summary>
	public abstract class BasePreInitedPool<T> : BasePrefabPool<T> where T : class, IPoolableGameObject
	{
		private bool _isAlreadyInitialized = false;
		private bool _isInitialized = false;

		protected BasePreInitedPool(IAssetService assetService, DiContainer diContainer) : base(assetService, diContainer)
		{
		}


		public virtual async void Initialize(List<string> ids, int count = 1)
		{
			Debug.Assert(count > 0);

			_isInitialized = true;

			await UniTask.WhenAll(ids.Select(id => PreloadPrefab(id, count)));

			_isAlreadyInitialized = true;

			_assetService.UnloadUnusedAssets();
		}

		private async UniTask PreloadPrefab(string id, int count)
		{
			var prefab = await LoadPrefab(id);

			for (var i = 0; i < count; i++)
			{
				var unit = CreateNewIntance<T>(id, prefab);
				ReleaseUnit(unit.Index);
			}

			_assetService.ReleaseAsset(GetAssetName(id), GetType(), false);
		}

		protected override OutT CreateNewIntance<OutT>(string id, GameObject prefab)
		{
			if (_isAlreadyInitialized || !_isInitialized)
				Debug.LogError("Ты используешь неправильный пул");
			// Не нужно пытаться создать новый экземпляр этого типа, нужно всегда пользоваться единственным, заранее созданным экземляром.
			// Если нужен второй экземпляр - используй, например, BaseCachedPrefabPool.

			var instance = base.CreateNewIntance<OutT>(id, prefab);

			return instance;
		}
	}
}
