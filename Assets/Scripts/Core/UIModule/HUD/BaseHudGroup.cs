using System.Collections.Generic;
using UnityEngine;

namespace UApp.Core.UI.HUD
{
    /// <summary>
    /// Базовый компонент HUD группы.
    /// Накидываем его реализацию на HUD группу.
    /// В группу групируем несколько иконок хада которые находятся в визуальной близости и будуть скрываться и показываться одновременно
    /// </summary>
    public abstract class BaseHudGroup : MonoBehaviour
    {
        public HudGroup group;
        /// <summary>
        /// Спрятать группу
        /// </summary>
        /// <param name="except">Спрятать все элементы в группе кроме этих</param>
        /// <param name="animate">Спрятать с анимацией или без</param>
        public abstract void Hide(List<string> except, bool animate = true, float delay = 0);
        /// <summary>
        /// Показать группу
        /// </summary>
        public abstract void Show(bool interactable);
    }
}