using UApp.Core.UI.Components;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Компонент для двоййной плашки типса которая может отображаться сверху или книзу от фокуса в зависимости от положения на экране
    /// </summary>
    public class UpBottomTooltip : MonoBehaviour
    {
        [SerializeField] private RectTransform _upRect;
        [SerializeField] private BindLocale _headerUp;
        [SerializeField] private BindLocale _messadeUp;
        [SerializeField] private RectTransform _bottomRect;
        [SerializeField] private BindLocale _headerBottom;
        [SerializeField] private BindLocale _messadeBottom;
        public void Setup(string header, string message)
        {
            if (_headerUp != null)
            {
                if (!string.IsNullOrEmpty(header))
                {
                    _headerUp.gameObject.SetActive(true);
                    _headerUp.Localize(header);
                }
                else
                    _headerUp.gameObject.SetActive(false);
            }

            if (_headerBottom != null)
            {
                if (!string.IsNullOrEmpty(header))
                {
                    _headerBottom.gameObject.SetActive(true);
                    _headerBottom.Localize(header);
                }
                else
                    _headerBottom.gameObject.SetActive(false);
            }

            _messadeUp.Localize(message);
            _messadeBottom.Localize(message);
        }
        public void SetActive(bool value)
        {
            if (value)
            {
                var pos = Camera.main.WorldToViewportPoint(this.transform.position);

                _upRect.gameObject.SetActive(pos.y < 0.5f);
                _bottomRect.gameObject.SetActive(pos.y >= 0.5f);
            }
            else
            {
                _upRect.gameObject.SetActive(false);
                _bottomRect.gameObject.SetActive(false);
            }
        }
    }
}
