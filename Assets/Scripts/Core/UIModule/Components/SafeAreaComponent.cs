using UnityEngine;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Это плагин - Safe Area Helper.
    /// Текущий компонент нужно повесить на родителя игрового UI. Текущий класс будет автоматически
    /// уменьшать рабочею абласть экрана по ширине (горизонтальная проекция), что бы иконки UI не
    /// оказались под камерой или бровью на айфонах и т.д.
    /// 
    /// Safe area implementation for notched mobile devices. Usage:
    ///  (1) Add this component to the top level of any GUI panel. 
    ///  (2) If the panel uses a full screen background image, then create an immediate child and put the component on that instead, with all other elements childed below it.
    ///      This will allow the background image to stretch to the full extents of the screen behind the notch, which looks nicer.
    ///  (3) For other cases that use a mixture of full horizontal and vertical background stripes, use the Conform X & Y controls on separate elements as needed.
    /// </summary>
    public class SafeAreaComponent : MonoBehaviour
    {
        /// <summary>
        /// Если ConformX == false, значит не обрезать рабочею область по ширине (горизонтальная проекция)
        /// То есть, если ConformX == false, то ничего текущий класс делать не будет с рабочей областью
        /// </summary>
        [SerializeField] 
        bool _conformX = true;
        
        /// <summary>
        /// Если ConformY == false, значит не обрезать рабочею область по высоте
        /// То есть, если ConformY == false, то ничего текущий класс делать не будет с рабочей областью
        /// </summary>
        [SerializeField] 
        bool _conformY = true; 
        
        /// <summary>
        /// Если истина, то обрезание рабочей области по ширине будет зеркальным. Например, отрезали рабочею область
        /// слева на 80 пиксеоей, потому что там камера девайса находится, значит обрезать рабочею область и с права
        /// на 80 пикселей
        /// </summary>
        [SerializeField] 
        bool _xBorderIsMirror = true;

        [SerializeField] private int antiSafeX = 30;
        [SerializeField] private int antiSafeY = 25;
        
        private RectTransform _panel;
        private Rect _lastSafeArea = new Rect (0, 0, 0, 0);
        private Vector2Int _lastScreenSize = new Vector2Int (0, 0);
        private ScreenOrientation _lastOrientation = ScreenOrientation.AutoRotation;
        
        

        void Awake ()
        {
            _panel = GetComponent<RectTransform> ();

            if (_panel == null) {
                Debug.LogError ("Cannot apply safe area - no RectTransform found on " + name);
                Destroy (gameObject);
            }

            Refresh ();
        }

        void Update ()
        {
            Refresh ();
        }

        void Refresh ()
        {
            Rect safeArea = GetSafeArea ();

            if (safeArea != _lastSafeArea
                || Screen.width != _lastScreenSize.x
                || Screen.height != _lastScreenSize.y
                || Screen.orientation != _lastOrientation)
            {
                // Fix for having auto-rotate off and manually forcing a screen orientation.
                // See https://forum.unity.com/threads/569236/#post-4473253 and https://forum.unity.com/threads/569236/page-2#post-5166467
                _lastScreenSize.x = Screen.width;
                _lastScreenSize.y = Screen.height;
                _lastOrientation = Screen.orientation;

                ApplySafeArea (safeArea);
            }
        }

        /// <summary>
        /// Текущий метот возвращает рабочею область, взависимости от ориентации девайса
        /// Рабочая область имеет позиционирование в левом углу и размер
        /// </summary>
        private Rect GetSafeArea ()
        {
            Rect safeArea = Screen.safeArea;
            return safeArea;
        }

        /// <summary>
        /// Создать рабочею область
        /// </summary>
        private void ApplySafeArea (Rect r)
        {
            _lastSafeArea = r;

            // Ignore x-axis?
            if (!_conformX)
            {
                r.x = 0;
                r.width = Screen.width;
            }

            // Ignore y-axis?
            if (!_conformY)
            {
                r.y = 0;
                r.height = Screen.height;
            }

            // Если рабочая область по горизонтали была отрезана с одной стороны, то отдезать ее и с обратной
            // Делаем отступы одинаковие с двух сторон по максимальному отступу
            if (_xBorderIsMirror)
            {
                var left = r.position.x;
                var right = Screen.width - left - r.size.x;

                if (left > right)
                {
                    var diff = left - right;
                    r.size = new Vector2(r.size.x - diff, r.size.y);
                }
                else if (left < right)
                {
                    var diff = right - left;
                    r.position = new Vector2(r.position.x + diff, r.position.y);
                    r.size = new Vector2(r.size.x - diff, r.size.y);
                }
            }

            if (_conformX)
            {
                if (r.x > antiSafeX)
                {
                    r.x -= antiSafeX;
                    r.width += antiSafeX;
                }

                if (Screen.width - r.width > antiSafeX)
                {
                    r.width += antiSafeX;
                }
            }

            if (_conformY && r.y > antiSafeY)
            {
                r.y -= antiSafeY;
            }

            // Check for invalid screen startup state on some Samsung devices (see below)
            if (Screen.width > 0 && Screen.height > 0)
            {
                // Convert safe area rectangle from absolute pixels to normalised anchor coordinates
                Vector2 anchorMin = r.position;
                Vector2 anchorMax = r.position + r.size;
                anchorMin.x /= Screen.width;
                anchorMin.y /= Screen.height;
                anchorMax.x /= Screen.width;
                anchorMax.y /= Screen.height;
                
                // Fix for some Samsung devices (e.g. Note 10+, A71, S20) where Refresh gets called twice and the first time returns NaN anchor coordinates
                // See https://forum.unity.com/threads/569236/page-2#post-6199352
                if (anchorMin.x >= 0 && anchorMin.y >= 0 && anchorMax.x >= 0 && anchorMax.y >= 0)
                {
                    _panel.anchorMin = anchorMin;
                    _panel.anchorMax = anchorMax;
                }
            }
        }
    }
}
