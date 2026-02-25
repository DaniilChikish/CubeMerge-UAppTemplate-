using UApp.Core.UI.Windows.Controllers;
using UApp.Core.UI.Windows.Components;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Компонент хранит ссылки на необходимые для настройки компоненты
    /// и при инициализации в наследнике <see cref="BasePlantWindowController"/>
    /// передается id выращиваемого продукта (нужно для использования в туториальной команде по сбору/посадке)
    /// </summary>
    public class GrowableItemComponent : MonoBehaviour
    {
        [SerializeField] private HoverComponent _hoverComponent;
        [SerializeField] private Image _icon;
        [SerializeField] private GameObject _star;
        [SerializeField] private TextMeshProUGUI _levelField;

        [SerializeField] private List<EventInfoPointsView> _eventInfoViews;

        public HoverComponent HoverComponent => _hoverComponent;
        public Image Icon => _icon;
        public GameObject Star => _star;
        public TextMeshProUGUI LevelField => _levelField;
        
        public string GrowableId { get; private set; }

        public void Initialize(string growableId)
        {
            GrowableId = growableId;
        }

        public void EnableEventIcon(List<(Sprite, int)> items, bool isActiveState = true)
        {
            int i = 0;
            for (; i < items.Count; i++)
            {
                _eventInfoViews[i].gameObject.SetActive(true);
                _eventInfoViews[i].EnableEventIcon(items[i].Item1, items[i].Item2, isActiveState);
            }
            for(;i<_eventInfoViews.Count;i++)
            {
                _eventInfoViews[i].gameObject.SetActive(false);
            }
        }
    }
}