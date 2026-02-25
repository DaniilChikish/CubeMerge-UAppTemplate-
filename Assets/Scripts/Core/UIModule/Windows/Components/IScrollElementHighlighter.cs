using UApp.Core.Main.Interfaces;
using System;

namespace UApp.Core.UI.Interfaces
{
    /// <summary>
    /// Интерфейс для реализации подсветки айтемов в списке.
    /// Поведение предполагает, что
    /// 1. визуализируется фокус на нужном элементе
    /// 2. остальные элементы анимируются заданным образом, как-бы реагируя на изменение фокусного айтема
    /// </summary>
    public interface IScrollElementHighlighter : IMonoBehaviour
    {
        event Action<IScrollElementHighlighter> PutIntoPool;
        event Action<IScrollElementHighlighter> ReceivedFromPool;

        /// <summary>
        /// подсветка на фокусируемом элементе
        /// </summary>
        /// <param name="value">в зависимости от значения вкл/выкл подсветку</param>
        /// <param name="withBump">анимировать скейл и позицию</param>
        void SetFocus(bool value, bool withBump = true);
        
        /// <summary>
        /// удаляем визуализацию фокуса
        /// </summary>
        void RemoveFocus();
        
        /// <summary>
        /// поведение неподсвеченного элемента, в момент изменения фокусного
        /// </summary>
        /// <param name="offset">сдвиг в сторону от элемента на котором фокус</param>
        void HandleUnfocusedItem(float offset);
    }
}