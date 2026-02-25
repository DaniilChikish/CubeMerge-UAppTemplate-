using Cysharp.Threading.Tasks;
using UApp.Core.UI.Windows.Controllers;
using UApp.Core.Main.Interfaces;
using System.Collections.Generic;
using UnityEngine;

namespace UApp.Core.UI.Interfaces
{
    /// <summary>
    /// Окна открываються по сигналу <see cref="OpenWindowSignal"/>, в него нужно передать имя префаба и по желанию поведение, вес, эффект от клика мимо окна и кастомные параметры.
    ///     Настройки в сигнала имеют высший приоритет чем настройки из префаба
    /// Вес окна: если задать окнам вес, то окна будут открываться в своей последовательности зависимо от поведения (сначала большой вес)
    /// Поведение: это то, как будет вести себя окно при открытии. Пример: скрывать, закрывать другие окна либо открываться поверх других.
    /// Параметры: кастомные параметры для окна
    /// <see cref="WindowMissClickEffect"/>: что произойдет при клике мимо окна, нычего (можно кликать мимо окна), блокирует клики, окно закроется
    /// Также если выбрано действие "нычего (можно кликать мимо окна)", то не будет создан фейдер для окна.
    ///
    /// Если вес одинаковый, то первым откроеться то окно, которое первое инстанциировалось.
    /// Окна инстанциируються асинхронно.
    ///
    /// Закрываем окна через сигнал <see cref="CloseWindowSignal"/> параметр - тип окна, который нужно закрыть.
    ///
    /// Отрыть одно и то же окно нельзя отрыть 2 раза одновременно
    /// </summary>
    public interface IWindowManager : IAsyncBootable
    {
        Canvas GUI { get; }

        bool HasOpenWindow();
        bool HasWindowInQueue();

        bool HasOpenWindowByInterface<T>() where T : class;

        IWindowController GetTopWindow();
        List<IWindowController> GetOpenedWindows();

        /// <summary>
        /// получить окно по типу его контроллера
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns>инстанс окна заданного типа</returns>
        T GetOpenWindow<T>() where T : class, IWindowController;

        /// <summary>
        /// получить открытое окно по интерфейсу его контроллера
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns>инстанс окна реализующего интерфейс типа T</returns>
        T GetOpenWindowByInterface<T>() where T : class;

        /// <summary>
        /// асинхронно получить открытое окно по интерфейсу его контроллера
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        UniTask<T> GetOpenWindowByInterfaceAsync<T>() where T : class;

        /// <summary>
        /// асинхронно получить открытое окно по интерфейсу его контроллера, при этом исключая окно, ссылка на которое была передана в параметре
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        UniTask<T> GetOpenedWindowByInterfaceExcludeAsync<T>(IWindowController exclude) where T : class;

        /// <summary>
        /// получить окно из очереди на окрытие, предполагается, что окно точно должно быть открыться
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        UniTask<T> GetWindowFromQueueAsync<T>() where T : class, IWindowController;

        /// <summary>
        /// получить все окна из очереди
        /// </summary>
        /// <returns></returns>
        List<IWindowController> GetAllWindowFromQueue();

        bool IsWindowOpened(string prefabName);
        /// <summary>
        /// Вікно в черзі на відкриття або відкривається
        /// </summary>
        /// <param name="prefabName"></param>
        /// <returns></returns>
        bool IsWindowOpening(string prefabName);
        IWindowController GetOpenedWindow(string prefabName, bool substring = false);  
    }
}