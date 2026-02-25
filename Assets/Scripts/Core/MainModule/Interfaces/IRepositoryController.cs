using System;
using System.Collections.Generic;
using Utility.Extensions;

namespace Core.MainModule.Interfaces
{
    /// <summary>
    /// Интерфейс для базового репозитория
    /// </summary>
	public interface IRepositoryController<T>
    {
        void AddItem(T item);

        void AddRange(IEnumerable<T> range);

        void AddRangeForeachSingle(IEnumerable<T> range);

        void RemoveItem(T item);

        ICollection<T> GetCollection(); //TODO: выбрать область абстракции IList<T> (более удобный) или IEnumerable<T> (более абстрагированный)

        T TryGetFromIndex(int index);

        void ExecuteForAll(Action<T> execute);

        void SetupNewCollection(ICollection<T> newList);
    }

    public class BaseRepositoryControllerHashSet<T> : BaseRepositoryControllerList<T>
    {
        private HashSet<T> _hashSetCollection;

        public BaseRepositoryControllerHashSet(IEqualityComparer<T> comparer)
        {
            _hashSetCollection = new HashSet<T>(comparer);
        }

        public override void AddItem(T item)
        {
            _hashSetCollection.Add(item);
        }

        public override ICollection<T> GetCollection()
        {
            return _hashSetCollection;
        }

        public override void AddRange(IEnumerable<T> range)
        {
            range.ForEach(AddItem);
        }

        public override void AddRangeForeachSingle(IEnumerable<T> range)
        {
            AddRange(range);
        }

        public override void RemoveItem(T item)
        {
            _hashSetCollection.Remove(item);
        }

        public override void SetupNewCollection(ICollection<T> newList)
        {
            _hashSetCollection.Clear();
            AddRange(newList);
        }
    }

    /// <summary>
    /// Базовый класс репозитория реализованный через лист. Подходит для большинства задач над коллекциями
    /// Дополнительное поведение можно переопределить через наследование
    /// </summary>
    public class BaseRepositoryControllerList<T> : IRepositoryController<T>
    {
        private List<T> _currentCollection = new List<T>();

        public virtual void AddItem(T item)
        {
            GetCollection().Add(item);
        }

        public virtual void AddRange(IEnumerable<T> range)
        {
            _currentCollection.AddRange(range);
        }

        public virtual void AddRangeForeachSingle(IEnumerable<T> range)
        {
            range.ForEach(AddItem); //1: через существующий AddItem по одиночке
            //GetCollection()().AddRange(range); //2: более оптимизированный способ роботы над коллекциями
        }

        public virtual void ExecuteForAll(Action<T> execute)
        {
            GetCollection().ForEach(execute);
        }

        public virtual ICollection<T> GetCollection()
        {
            return _currentCollection;
        }

        public virtual T TryGetFromIndex(int index)
        {
            return _currentCollection[index];
        }

        public virtual void RemoveItem(T item)
        {
            GetCollection().Remove(item);
        }

        public virtual void SetupNewCollection(ICollection<T> newList)
        {
            GetCollection().Clear();
            AddRange(newList);
        }
    }
}
