using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace UApp.Core.Services.Assets
{
	/// <summary>
	/// Класс расширяющий базовый функционал пула объектов.
	/// Данный класс имеет словарь ранее загруженных перфабов, для более быстрого и удобного инстанцииорования новых экземпляров.
	/// 
	/// Самый "базовый" из наследников BasePrefabPool.
	/// </summary>
	public abstract class BaseCachedPrefabPool<T> : BasePrefabPool<T> where T : class, IPoolableGameObject
	{

		/// <summary>
		/// Используемые префабы юнитов
		/// </summary>
		protected readonly Dictionary<string, GameObject> _prefabs = new Dictionary<string, GameObject>();

		/// <summary>
		/// Список префабов которые загружаются в данный момент. Нужно для сценариев когда разные источники 
		/// пытаются в одно время получить одинаковый объект.
		/// </summary>
		protected readonly List<string> _loadingPrefabs = new List<string>();


		public BaseCachedPrefabPool(IAssetService assetService, DiContainer diContainer) : base(assetService, diContainer)
		{
			
		}

		protected override async UniTask<GameObject> LoadPrefab(string id)
		{
			if (_prefabs.ContainsKey(id))
				return _prefabs[id];

			if (_loadingPrefabs.Contains(id))
			{
				await UniTask.WaitWhile(() => !_prefabs.ContainsKey(id) || _loadingPrefabs.Contains(id));
			}
			else
			{
				_loadingPrefabs.Add(id);

				var prefab = await base.LoadPrefab(id);

				_loadingPrefabs.Remove(id);

				if (_prefabs == null)
				{
					Debug.LogError($"Cant load prefab for id \"{id}\" at path: {PrefabFolder}.");
				}

				_prefabs.Add(id, prefab);
			}

			return _prefabs[id];
		}
	}
}
