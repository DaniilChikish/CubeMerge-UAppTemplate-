using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Core.UI.Windows.Controllers
{
    /// <summary>
    /// Класс который упрощает управление LoopScrollRect
    /// Нужно только вызыва
    /// </summary>
    [RequireComponent(typeof(LoopScrollRect))]
    [DisallowMultipleComponent]
    public class LoopScrollController : MonoBehaviour, ILoopScrollPrefabSource, ILoopScrollDataSource
    {
        [Inject] private DiContainer _diContainer;

        /// <summary>
        /// Префаб который будет в скролле
        /// </summary>
        [SerializeField] BaseLoopScrollItem item;
        
        /// <summary>
        /// Скролл которым управляем
        /// </summary>
        [SerializeField] private LoopScrollRect scroll;

        private readonly Dictionary<Transform, BaseLoopScrollItem> _pool =
            new Dictionary<Transform, BaseLoopScrollItem>();

        private readonly Dictionary<Transform, BaseLoopScrollItem> _itemInUse =
            new Dictionary<Transform, BaseLoopScrollItem>();

        private object[] _data;

        /// <summary>
        /// визуализируемые элементы скролла конкретного типа
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public IEnumerable<T> GetItems<T>() => _itemInUse.Values.Cast<T>();
        
        /// <summary>
        /// визуализируемые элементы скролла 
        /// </summary>
        /// <returns></returns>
        public List<BaseLoopScrollItem> GetItems() => _itemInUse.Values.ToList();

        public GameObject GetFreeObject(int index)
        {
            if (_pool.Count == 0)
            {
                return CreateItem();
            }

            var candidate = _pool.First();
            var item = candidate.Value;
            
            _pool.Remove(candidate.Key);
            _itemInUse.Add(candidate.Key, item);

            candidate.Key.gameObject.SetActive(true);
            
            item.ReceiveFromPool();
            return candidate.Key.gameObject;
        }

        public void ReturnObject(Transform trans)
        {
            var candidate = _itemInUse[trans];
            candidate.Release();
            _itemInUse.Remove(trans);
            _pool.Add(trans, candidate);
            trans.gameObject.SetActive(false);
            trans.SetParent(transform, false);
        }

        private GameObject CreateItem()
        {
            var x = Instantiate(item, transform);
            _diContainer.InjectGameObject(x.gameObject);
            _itemInUse.Add(x.transform, x);
            return x.gameObject;
        }

        public void ProvideData(Transform trans, int idx)
        {
            var item = _itemInUse[trans];
            var data = _data[idx];
            item.ProvideData(data);
        }

        /// <summary>
        /// Задать данные которые будут в скролле
        /// </summary>
        /// <param name="data"></param>
        public void SetData(IEnumerable<object> data)
		{
			SetDataInternal(data);

			scroll.prefabSource = this;
			scroll.dataSource = this;

			scroll.RefillCells();
		}

        public void UpdateData(IEnumerable<object> data, bool refreshBounds = true)
        {
            SetDataInternal(data);
            scroll.RefreshCells(refreshBounds);
        }

        public void UpdateData(int index, object data)
        {
            _data[index] = data;
        }

        public void UpdateDataAndJumpToEnd(IEnumerable<object> data, float speed = 1000)
        {
            UpdateData(data);
            scroll.ScrollToCell(_data.Length - 1, speed);
        }

        public BaseLoopScrollItem GetItem(int index)
        {
            return _itemInUse[scroll.GetItemAtIndex(index)];
        }

        private void SetDataInternal(IEnumerable<object> data)
        {
            _data = data.ToArray();
            scroll.totalCount = _data.Length;
        }
        public void ScrollToCell(int index, float time) => scroll.ScrollToCellWithinTime(index, time);
        public void NormalizedScroll(int index, float time) => scroll.NormalizedScrollTo(index, time);
        public void NormalizedScroll(Vector2 position, float time) => scroll.NormalizedScrollTo(position, time);
    }
}