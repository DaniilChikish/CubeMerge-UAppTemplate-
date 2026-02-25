using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace UApp.Core.Services.Assets
{
	/// <summary>
	/// Класс расширяющий базовый функционал пула объектов.
	/// Данный пул предназначен для работы со "статическими" объектами. 
	/// Принципиальное отличие от предка - после создания первого экзепляра с определенным идентификтором:
	///  1) соответствующий префаб будет выгружен из памяти;
	///  2) первый созданный экзепляр попадет в список <see cref="InstancesDictionary"/>;
	///  3) для создания новых экземпляров (с темже идентификтором) префабом будет выступать имеющийся (первый) экземпляр.
	/// </summary>
	public abstract class BaseStaticItemPool<T> : BasePrefabPool<T> where T : class, IPoolableGameObject
	{
		private Dictionary<string, GameObject> InstancesDictionary = new Dictionary<string, GameObject>();

		public BaseStaticItemPool(IAssetService assetService, DiContainer diContainer) : base(assetService, diContainer)
		{
		}

		protected override async UniTask<GameObject> LoadPrefab(string id)
		{
			if (!InstancesDictionary.ContainsKey(id))
			{
				return await base.LoadPrefab(id);
			}
			
			return InstancesDictionary[id].gameObject;
		}

		protected override OutT CreateNewIntance<OutT>(string id, GameObject prefab)
		{
			var instance = base.CreateNewIntance<OutT>(id, prefab);

			if (!InstancesDictionary.ContainsKey(id))
			{
				InstancesDictionary.Add(id, instance.gameObject);
				_assetService.ReleaseAsset(GetAssetName(id), GetType());
			}

			return instance;
		}
	}
}
 