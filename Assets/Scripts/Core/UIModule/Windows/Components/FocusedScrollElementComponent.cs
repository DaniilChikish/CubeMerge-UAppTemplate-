using Cysharp.Threading.Tasks;
using UApp.Core.UI.Interfaces;
using UApp.Core.UI.Windows.Controllers;
using System.Linq;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Подсвечивает и анимирует айтем скролла определенным образом, при этом также реализована анимация легкого
    /// "расталкивания" элементов находящихся по обе стороны от выделенного айтема
    /// Работает с элементами, которые реализуют интерфейс <see cref="IScrollElementHighlighter"/> и являются MonoBehaviour
    /// </summary>
    /// <typeparam name="T">интерфейс айтемов скролла</typeparam>
    public class FocusedScrollElementComponent<T> where T : MonoBehaviour, IScrollElementHighlighter
    {
        private T _higlightedItem;
        private T[] _items;
        private string _highlightedName;
        private LoopScrollController _scrollController;

        public FocusedScrollElementComponent(LoopScrollController scrollController)
        {
            _scrollController = scrollController;
        }

        public async void Highlight(string focusedUnit, T[] items)
        {
            _items = items;
            
            await UniTask.DelayFrame(1);

            var notHighlightedItems = new T[_items.Length - 1];
            var counter = 0;
            
            foreach (var item in _items)
            {
                if (item.gameObject.name == focusedUnit)
                    _higlightedItem = item;
                else
                {
                    item.SetFocus(false);
                    notHighlightedItems[counter] = item;
                    counter++;
                }
            }
            
            if(_higlightedItem == null)
                return;

            _higlightedItem.SetFocus(true);
            _highlightedName = _higlightedItem.gameObject.name;
            _higlightedItem.ReceivedFromPool += OnReceivedFromPool;
            _higlightedItem.PutIntoPool += OnPutIntoPool;

            await UniTask.DelayFrame(5);
            
            var higlightItemXPos = _higlightedItem.transform.localPosition.x;
            for (var i = 0; i < notHighlightedItems.Length; i++)
            {
                var item = notHighlightedItems[i];
                var offset = 20 / (i + 1);
                item.HandleUnfocusedItem(item.transform.localPosition.x > higlightItemXPos? offset : -offset);
            }
        }

        private void OnReceivedFromPool(IScrollElementHighlighter item)
        {
            // TODO ориентация на имя айтема в иерархии скорее костыль, подумать об уникальном айдишнике
            var displayedItems = _scrollController.GetItems().Select(o => o.gameObject.name);
            if (displayedItems.Contains(_highlightedName))
            {
                item.SetFocus(true, false);
            }
        }
        
        private void OnPutIntoPool(IScrollElementHighlighter item)
        {
            item.RemoveFocus();
        }

        public void TryKillHighlight()
        {
            if(_higlightedItem == null)
                return;
            
            _higlightedItem.SetFocus(false);
            _higlightedItem.ReceivedFromPool -= OnReceivedFromPool;
            _higlightedItem.PutIntoPool -= OnPutIntoPool;
            _higlightedItem = null;
            _highlightedName = null;
        }

        public void Dispose()
        {
            if(_higlightedItem == null)
                return;
            
            _higlightedItem.ReceivedFromPool -= OnReceivedFromPool;
            _higlightedItem.PutIntoPool -= OnPutIntoPool;
            _higlightedItem = null;
            _highlightedName = null;
            
            if(_items == null)
                return;
            
            foreach (var item in _items)
                item.SetFocus(false);
        }
    }
}