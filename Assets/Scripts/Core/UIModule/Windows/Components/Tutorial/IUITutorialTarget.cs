using System;
using UApp.Core.Main.Interfaces;
using UnityEngine;

namespace UApp.Core.UI.Interfaces
{
    /// <summary>
    /// Интерфей для компонентов юая на которые узавствуют в туториале и на которых необходима фокусировка
    /// </summary>
    public interface IUITutorialTarget : IMonoBehaviour
    {
        /// <summary>
        /// Ключ вызываемого элемента
        /// </summary>
        string Key { get; }
        /// <summary>
        /// Трансформ на которую будет выполнен фокус
        /// </summary>
        RectTransform Rect { get; }
        /// <summary>
        /// Сдвиг позиции фокуса относительно позиции трансформа
        /// </summary>
        Vector2 PositionOffset { get; }
        /// <summary>
        /// Сдвиг размера фокуса относительно размера трансформа
        /// </summary>
        Vector2 SizeOffset { get; }
        /// <summary>
        /// Является ли форма фокуса квадратной
        /// </summary>
        bool IsSquare { get; }
        /// <summary>
        /// Нужно ли все время обновлять позицию трансформа
        /// </summary>
        bool UpdatePosition { get; }
        /// <summary>
        /// Действие на клик во время туториала
        /// </summary>
        Action OnClick { get; }
        /// <summary>
        /// Действие при наведении указателя на объект во время туториала
        /// </summary>
        Action OnSelect { get; }
        /// <summary>
        /// На кнопку натиснули. Використовується для візуального підтвердження натискання
        /// </summary>
        Action OnTouchDown { get; }
        /// <summary>
        /// Дополнительный эффект подсвечивания при выполнении команды подсветки
        /// </summary>
        /// <param name="enable"></param>
        void Highlight(bool enable);
        void SetInteractable(bool enable);
    }
}
