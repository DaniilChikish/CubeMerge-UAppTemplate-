using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace UApp.Core.Services.Assets
{
    /// <summary>
    /// Базовый класс реализующий пул объектов.
    /// Данный класс не выгружает из памяти загруженные префабы, и предполагается, что вы будете использовать классы наследники:
    /// <see cref="BaseCachedPrefabPool{T}"/>
    /// <see cref="BaseStaticItemPool{T}"/>
    /// <see cref="BasePreInitedPool{T}"/>
    /// 
    /// Данный пул может:
    ///   * Загрузить префаб с помощью <see cref="IAssetService"/>. 
    ///       Требуется реализовать <see cref="PrefabFolder"/> и передать идентификатор (имя) префаба.
    ///   * Интсанцииорвать и "заинжектить" новый экземпляр.
    ///   * Хранить список созданных и используемых экземпляров. <see cref="Instants"/>.
    ///   * Хранить список созданных и возвращенных в пул экземпляров. <see cref="_freeObjects"/>.
    ///   * Выдавать и возвращать экземпляры из пула.
    /// 
    /// Для того чтобы вернуть экземпляр в пул, вызовите :
    ///   ReleaseUnit(IPoolableGameObject.Index).
    ///   
    /// Остальное пул сделает сам.
    /// </summary>
    public abstract class BasePrefabPool<T> where T : class, IPoolableGameObject
    {
        protected readonly IAssetService _assetService;
        protected readonly DiContainer _diContainer;
        protected abstract string PrefabFolder { get; }

        protected string GetAssetName(string id) { return $"{PrefabFolder}{id}.prefab"; }

        /// <summary>
        /// Юниты которые используються. Стоят на карте
        /// </summary>
        public readonly List<T> Instants = new List<T>();
        /// <summary>
        /// Свободные юнити которые можно выставить на карту
        /// </summary>
        protected readonly List<T> _freeObjects = new List<T>();

        public BasePrefabPool(IAssetService assetService, DiContainer diContainer)
        {
            _diContainer = diContainer;
            _assetService = assetService;
        }

        /// <summary>
        /// Получить свободный юнит либо заспавнить новый
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual UniTask<T> GetFreeUnit(string id)
        {
            return GetFreeUnitInternal<T>(id);
        }

        public virtual UniTask<OutT> GetFreeUnit<OutT>(string id) where OutT : T
        {
            return GetFreeUnitInternal<OutT>(id);
        }

        protected async UniTask<OutT> GetFreeUnitInternal<OutT>(string id) where OutT : T
        {
            
            var freeUnit = (OutT)GetFreeUnitFromPool(id);

            if (freeUnit != null)
                return freeUnit;

            try
			{
				var prefab = await LoadPrefab(id);

				return CreateNewIntance<OutT>(id, prefab);
			}
			catch (Exception e)
            {
                Debug.LogError($"Fail get prefab by key {id}. Error:{e.Message}");
                return default;
            }
        }

		protected virtual OutT CreateNewIntance<OutT>(string id, GameObject prefab) where OutT : T
		{
			var unitInstance = _diContainer.InstantiatePrefab(prefab).GetComponent<OutT>();
			unitInstance.gameObject.name = id;
			Instants.Add(unitInstance);

			unitInstance.gameObject.SetActive(true);
			return unitInstance;
		}

		protected virtual T GetFreeUnitFromPool(string id)
        {
            var freeUnit = _freeObjects.FirstOrDefault(x => x.Id == id);
            if (freeUnit != null)
            {
                _freeObjects.Remove(freeUnit);
                Instants.Add(freeUnit);
                freeUnit.gameObject.SetActive(true);
                return (T)freeUnit;
            }

            return null;
        }

        protected virtual async UniTask<GameObject> LoadPrefab(string id)
        {
            GameObject unitPrefab = null;
            
            try
            {
                unitPrefab = await _assetService.GetAssetAsync<GameObject>(GetAssetName(id), GetType());                        
            }
            catch (Exception e)
            {
                Debug.LogError($"Cant load prefab by key {id}. Error:{e.Message}");
            }            

            return unitPrefab;
        } 

        public UniTask PreloadUnit(string id)
        {
            if (_freeObjects.Exists(x => x.Id == id))
                return default;

            try
            {
                return LoadPrefab(id);
            }
            catch (Exception e)
            {
                Debug.LogError($"Cant find prefab by key {id}. Error:{e.Message}");
                return default;
            }
        }
        public async UniTask PreinstantiateUnit(string id)
        {
            var unit = await GetFreeUnit(id);
            ReleaseUnit(unit.Index);
        }

        /// <summary>
        /// Получить юнит который стоит на карте
        /// </summary>
        /// <param name="instanceId"></param>
        /// <returns></returns>
        public T GetInstance(int instanceId)
        {
            return Instants.Find(x => x.Index == instanceId);
        }

        /// <summary>
        /// Освободить обьект и поместить в список свободных.
        /// </summary>
        public void ReleaseUnit(int index)
        {
            var unit = Instants.FirstOrDefault(x => x.Index == index);
            if (unit == null)
                return;

            unit.Release();
            unit.gameObject.transform.SetParent(null);
            unit.gameObject.SetActive(false);
            Instants.Remove(unit);
            _freeObjects.Add(unit);
        }

        /// <summary>
        /// Освобождение всех используемых обьектов.
        /// </summary>
        public void ReleaseUnits()
        {
            foreach (var unit in Instants)
            {
                unit.Release();
                unit.gameObject.transform.SetParent(null);
                unit.gameObject.SetActive(false);
            }

            _freeObjects.AddRange(Instants);
            Instants.Clear();
        }
    }
    public interface IPoolableGameObject
    {
        GameObject gameObject { get; }
        string Id { get; }
        int Index { get; }
        void Release();
    }
}