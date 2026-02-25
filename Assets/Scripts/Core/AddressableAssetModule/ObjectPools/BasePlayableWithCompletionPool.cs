using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace UApp.Core.Services.Assets
{
    /// <summary>
    /// Базовый класс для реализации пула объектов, реализующих интерфейс <see cref="IPlayableWithCompletionCallback"/>
    /// Добавляемые в пул объекты запускают N кол-во систем и отслеживают их окончание, после чего возвращаются в пул
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BasePlayableWithCompletionPool<T> : MonoBehaviour where T : IPlayableWithCompletionCallback
    {
        [Inject] private DiContainer _diContainer;

        protected T fxRef;
        
        protected int startPoolCapacity = 20;
        protected int startPoolCount = 5;
        
        protected Stack<T> pool;
        
        protected virtual void Start()
        {
            InitializeFxReference();
            pool = new Stack<T>(startPoolCapacity);
            for (var i = 0; i < startPoolCount; i++)
                CreateFx();
        }

        protected abstract void InitializeFxReference();

        protected void CreateFx()
        {
            var fx = _diContainer.InstantiatePrefab(fxRef.gameObject, transform).GetComponent<T>();
            fx.gameObject.SetActive(false);
            pool.Push(fx);
        }

        protected void ReleaseFx(T fx)
        {
            fx.gameObject.SetActive(false);
            pool.Push(fx);
        }
        
        protected T GetFx()
        {
            if (pool.Count <= 0)
                CreateFx();
            return pool.Pop();
        }

        protected virtual void PlayFx(T fx, Vector3 pos)
        {
            fx.gameObject.transform.localPosition = new Vector3(pos.x, pos.y);
            fx.gameObject.SetActive(true);
            fx.Play(() => ReleaseFx(fx));
        }
        
        protected virtual void PlayFx(T fx)
        {
            fx.gameObject.SetActive(true);
            fx.Play(() => ReleaseFx(fx));
        }
    }
}