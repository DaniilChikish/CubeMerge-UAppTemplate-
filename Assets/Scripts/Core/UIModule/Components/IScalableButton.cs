using UnityEngine;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Интерфейс элемента (предполагается кнопка) реализующего изменение скейла при интерактивногм взаимодействии 
    /// </summary>
    public interface IScalableButton
    {
        /// <summary>
        /// убивает текущие анимации изменения скейла и переводит элемент в дефолтное состояние
        /// </summary>
        void KillScaleAndResetState();
        
        /// <summary>
        /// возвращает значение скейла в дефолтном состоянии
        /// </summary>
        Vector3 NormalStateScale { get; }
    }
}