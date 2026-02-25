using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

namespace UApp.Client.UI.Windows.Elements
{
    public abstract class BaseSkinnableComponent : MonoBehaviour
    {
        [SerializeField] private int _currentIndex;
        [SerializeField] private BaseSkinnableComponent[] _children;
        public abstract int SkinCount { get; }
        public int Skin => _currentIndex;

        public void SetSkin(int index)
        {
            if (index >= 0 && index < SkinCount)
            {
                _currentIndex = index;
                UpdateSkin();

                foreach (var component in _children)
                {
                    component.SetSkin(Skin);
                }
            }
        }

        protected abstract void UpdateSkin();

        [Button]
        private void UpdateHierarchy()
        {
            UpdateSkin();
            foreach (var component in _children)
            {
                component.SetSkin(Skin);
            }
        }
    }
}
