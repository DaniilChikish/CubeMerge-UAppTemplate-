using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    public class HorizonTabsController : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _tabObjects;
        private IGroupableToggleButton[] _toggleButtons;
        private int _tabIndex;

        public UnityEvent<int> onTabSelect { get; } = new UnityEvent<int>();
        public int index {  
            get=> _tabIndex; 
            set 
            {
                SelectTab(value);
            }
        }
        private void Start()
        {
            _toggleButtons = this.GetComponentsInChildren<IGroupableToggleButton>();
            _toggleButtons[0].SetIsOnWithoutNotify(true);
            _tabObjects[0].SetActive(true);
            _tabIndex = 0;

            for (int i = 0; i < _toggleButtons.Length; i++)
            {
                IGroupableToggleButton toggle = _toggleButtons[i];
                var index = i;
                toggle.onValueChanged.RemoveAllListeners();
                toggle.onValueChanged.AddListener((active) => SelectTab(index));
            } 
        }
        private void LateUpdate()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(this.transform as RectTransform);
        }
        private void SelectTab(int index, bool sendCallback = true)
        {
            if (index == _tabIndex)
                return;

            _toggleButtons[_tabIndex].SetIsOnWithoutNotify(false);
            _tabObjects[_tabIndex].SetActive(false);
            _tabIndex = index;
            _tabObjects[_tabIndex].SetActive(true);

            if (sendCallback)
            {
                onTabSelect.Invoke(index);
            }
        }
    }
}
