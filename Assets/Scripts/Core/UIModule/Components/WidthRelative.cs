using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    [ExecuteInEditMode]
    public class WidthRelative : MonoBehaviour
    {
        [SerializeField] private LayoutElement _layout;
        [SerializeField] private float _initialHeight;
        [SerializeField] private float _initialWidth;
        [SerializeField] private float _maxWidth;
        [SerializeField] private float _step;


        private void Update()
        {
            if (_layout == null) return;

            var rect = (RectTransform)transform;
            var delta = rect.sizeDelta.y - _initialHeight;
            var width = Mathf.Clamp(_initialWidth + delta * _step, _initialWidth, _maxWidth);

            _layout.preferredWidth = width;
        }
    }
}
