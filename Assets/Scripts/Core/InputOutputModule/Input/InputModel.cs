using UApp.Core.InputOutput.Interfaces;
using UnityEngine;

namespace UApp.Core.InputOutput
{
    /// <summary>
    /// Модель содержащая данные пользователского ввода
    /// </summary>
    public class InputModel : IInputModel
    {
        /// <summary>
        /// Текущее состояние InputController
        /// </summary>
        public InputState InputState { set; get; }

        /// <summary>
        /// Начальная позиция касания
        /// </summary>
        public Vector2 StartTouchPosition { set; get; }

        /// <summary>
        /// Текущее положение касания
        /// </summary>
        public Vector2 TouchPosition { set; get; }

        /// <summary>
        /// Общее смещение курсора от начала Драга до текущего момента
        /// </summary>
        public Vector2 DragDelta { set; get; }

        /// <summary>
        /// Смещение курсора во время драга за текущий кадр
        /// </summary>
        public Vector2 DragFrameDelta { set; get; }

        /// <summary>
        /// Разница в пикселях между текущим зумом и зумом на предыдущем кадре
        /// </summary>
        public float ZoomDelta { set; get; }

        /// <summary>
        /// Объект который находился под курсором под последним коликом. 
        /// Только для объектов с коллайедром и реализующий IInputHandler
        /// </summary>
        public IInputHandler LastMouseDownInputHandler { get; set; }

        /// <summary>
        /// Состояние игры (режим работы) системы ввода.
        /// Является суммой флагов.
        /// Механики взаимодействие с которыми осуществляется через систему ввода должны реагировать на события ввода только если им это разрешено в текущем состоянии.
        /// Пример использования: <see cref="RelocateUnitBehaviour.OnClick"/>
        /// </summary>
        public InputGameState GameState { set; get; }
    }

    public interface IInputModel
    {
        public InputState InputState { get; }
        public Vector2 StartTouchPosition { get; }
        public Vector2 TouchPosition { get; }
        public Vector2 DragDelta { get; }
        public Vector2 DragFrameDelta { get; }
        public float ZoomDelta { get; }
        public InputGameState GameState { get; }
    }
}