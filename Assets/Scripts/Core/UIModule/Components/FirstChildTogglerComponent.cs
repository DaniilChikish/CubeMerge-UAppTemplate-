using UnityEngine;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Компонент включает/выключает видимость первого чайлда в иерархии.
    /// Полезно для объектов на которых висит управляющий скрипт, а в иерархии есть только 1 чайлд - вью со всем контентом
    /// </summary>
    public class FirstChildTogglerComponent : MonoBehaviour
    {
        private Transform _child;

        public bool IsVisible => _child != null && _child.gameObject.activeSelf;

        private void Awake()
        {
            _child = transform.GetChild(0);
        }

        public void ToggleVisibility(bool value)
        {
            if (!_child)
                return;
            _child.gameObject.SetActive(value);
        }
    }
}