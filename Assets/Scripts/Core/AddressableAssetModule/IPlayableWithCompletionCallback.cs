using System;
using UnityEngine;

namespace UApp.Core.Services.Assets
{
    /// <summary>
    /// Интерфейс для объектов, реализующих запуск системы/систем и контроль за окончанием их проигрывания
    /// Используется, например, для объектов, управляющих системами частиц. Объект берется из пула,
    /// а по завершении проигрывания всех своих систем частиц, вызывается коллбек, который возвращает его обратно в пул
    /// 
    /// </summary>
    public interface IPlayableWithCompletionCallback
    {
        /// <summary>
        /// запускает проигрывание системы/систем и по завершении, вызывает коллбек
        /// </summary>
        /// <param name="completeCallback"></param>
        void Play(Action completeCallback);
        GameObject gameObject { get; }
    }
}