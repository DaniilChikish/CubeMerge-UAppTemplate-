using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Класс для простого управления вкладками в окнах.
    /// В префабе окна делаем пустой обьект на который накидываем этот скрипт.
    /// В дочерние обьекты добавляем обьекты <see cref="UiTabElement"/>. Сколько нужно вкладок столько и создаем обьектов.
    /// Из окна можем подписаться на выбор таба <see cref="onSelect"/> или выбрать таб через <see cref="SelectTab"/>.
    ///
    /// Если нужно отключить какой то таб делаем манипуляции над элементом таба.
    /// </summary>
    public class UiTabController : MonoBehaviour
    {
        protected Dictionary<int, IUiTabElement> tabs;
        public int SelectedTabKey { get; protected set; }

        protected Action<int> onSelect;

        public virtual void Initialize(Action<int> onSelect)
        {
            var elements = GetComponentsInChildren<IUiTabElement>();

            if (elements == null || elements.Length == 0)
            {
                Debug.LogError("Can't find tabs");
                return;
            }

            InitializeTabs(elements);
            this.onSelect = onSelect;
        }
        
        public IUiTabElement GetTab(int key)
        {
            tabs.TryGetValue(key, out var tab);
            if (tab == null)
                throw new Exception($"Tab not found. Key {key}");

            return tabs[key];
        }

        public void TryUpdateCounterOnTab(int index, int value)
        {
            var tab = tabs[index];
            var counter = tab.gameObject.GetComponentInChildren<CounterDisplayComponent>(true);
            if(counter == null || !counter.gameObject.activeInHierarchy)
                return;
            counter.SetValue(value);
        }

        protected virtual void InitializeTabs(IUiTabElement[] elements)
        {
            tabs = elements.ToDictionary(x => x.Key, x => x);
            foreach (var tab in elements)
            {
                tab.Deactivate();
                tab.OnClick += OnClickTab;
            }
        }

        protected void OnClickTab(int key)
        {
            SelectTab(key, false);
        }

        /// <summary>
        /// Игрок нажал на указаную вкладку
        /// </summary>
        /// <param name="key">id вкладки</param>
        /// <param name="forced"></param>
        public void SelectTab(int key, bool forced)
        {
            if (!tabs.ContainsKey(key))
            {
                Debug.LogError($"Tab not found. Key {key}");
                return;
            }
            if (SelectedTabKey == key && !forced)
                return;
            
            tabs[SelectedTabKey].Deactivate();
            tabs[key].Activate();
            
            SelectedTabKey = key;
            onSelect?.Invoke(key);
        }
        
        /// <summary>
        /// Активировать таб с заданным индексом не отсылая уведомления об этом
        /// Может быть полезно для активации скрытого (невидимого) таба, для того чтобы видимые автоматически получили неактивный стейт
        /// </summary>
        /// <param name="key"></param>
        public void SelectTabSilenltly(int key)
        {
            if (!tabs.ContainsKey(key))
            {
                Debug.LogError($"Tab not found. Key {key}");
                return;
            }

            tabs[SelectedTabKey].Deactivate();
            tabs[key].Activate();
            SelectedTabKey = key;
        }
    }
}