using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Скрипт вешаем на канвас с окнами
    ///
    /// При запуске игры, этот скрипт высчитывает оптимальное значение ширины/высоты экрана,
    /// и крутит ползунок Match в скрипте Canvas Scaler
    ///
    /// Достигается эффект наилучшего отображения размера игровых окно. Тоесть,
    /// окна на любых разрешениях экрана будут выглядеть хорошо
    /// </summary>
    public class ScaleWindowCanvasComponent : MonoBehaviour
    {
        /// <summary>
        /// Коэфициент соотношения сторон экрана
        /// </summary>
        private float _relation = 1.77f;

        void Start()
        {
            Rect safeArea = Screen.safeArea;
            _relation = safeArea.width / safeArea.height;

            if (_relation >= 1.77f)
            {
                SetScale(0.9f);
            }
            else if (_relation >= 1.45f && _relation < 1.77f)
            {
                SetScale(0.5f);
            }
            else if (_relation < 1.45f)
            {
                SetScale(0.1f);
            }
        }

        private void SetScale(float value)
        {
            var panel = GetComponent<CanvasScaler>();
            panel.matchWidthOrHeight = value;
        }
    }
}