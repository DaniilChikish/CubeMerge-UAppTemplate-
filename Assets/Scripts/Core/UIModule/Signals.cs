using UApp.Core.UI.HUD;
using UApp.Core.UI.Windows.Controllers;
using System.Collections.Generic;
using UnityEngine;

namespace UApp.Core.UI.Signals
{
    public class OpenWindowSignal
    {
        public string WindowName;
        public BaseWindowParams CustomParams = new BaseWindowParams();
        public OpenWindowSignal(string windowName)
        {
            WindowName = windowName;
        }
        public OpenWindowSignal(string windowName, BaseWindowParams @params)
        {
            WindowName = windowName;
            CustomParams = @params;
        }
    }

    /// <summary>
    /// Сигнал, когда окно начали закрывать
    /// Например: именно в момент клика по крестику
    /// </summary>
    public class CloseWindowSignal
    {
        /// <summary>
        /// Имя окна, которое нужно закрыть
        /// </summary>
        public string WindowName;

        /// <summary>
        /// ???
        /// </summary>
        public bool ReleaseWindowAfterClose;

        /// <summary>
        /// Нужно ли проиграть анимацию закрытия окна?
        /// </summary>
        public bool IsPlayCloseAnimation;

        /// <summary>
        /// 
        /// </summary>
        public bool ShowHud;

        public CloseWindowSignal(string windowName, bool releaseWindowAfterClose = false, bool isPlayCloseAnimation = true, bool showHud = true)
        {
            WindowName = windowName;
            ReleaseWindowAfterClose = releaseWindowAfterClose;
            IsPlayCloseAnimation = isPlayCloseAnimation;
            ShowHud = showHud;
        }
    }

    public abstract class WindowStateSignal
    {
        public string WindowName;

        public WindowStateSignal(string windowName)
        {
            WindowName = windowName;
        }
    }
    /// <summary>
    /// Сигнал, когда окно полностью открылось
    /// Полностью проигралась аннимация
    /// </summary>
    public class WindowOpenedSignal : WindowStateSignal
    {
        public WindowOpenedSignal(string windowName) : base(windowName)
        {
        }
    }
    /// <summary>
    /// Сигнал, когда окно полностью закрылось либо открытие отменили
    /// Полностью проигралась аннимация
    /// </summary>
    public class WindowClosedSignal : WindowStateSignal
    {
        public WindowClosedSignal(string windowName) : base(windowName)
        {
        }
    }

    /// <summary>
    /// Обновить состояние отображения UI панелей
    /// </summary>
    public class SetHudStateSignal
    {
        public HudState HudState;
        public float Delay;

        /// <summary>
        /// Обновить состояние отображения UI панелей
        /// </summary>
        /// <param name="hudState">какие группы отобразить</param>
        public SetHudStateSignal(HudState hudState, float delay = 0)
        {
            HudState = hudState;
            Delay = delay;
        }

        /// <summary>
        /// Обновить состояние отображения UI панелей
        /// </summary>
        /// <param name="hudState">какие группы отобразить</param>
        /// <param name="isBlockHideAnother">блокировать прятание тех групп, которые не указаны в hudState</param>
        public SetHudStateSignal(HudGroup group, List<string> enabledElements = null, bool isBlockHideAnother = false)
        {
            HudState = new HudState
            {
                enabledGroup = group,
                enabledElements = enabledElements,
                isBlockHideAnother = isBlockHideAnother
            };
        }
    }

    /// <summary>
    /// Вручную обновить состояние отображения UI панелей
    /// Есть стандартный сигнал обновления UI, это SetHudStateSignal
    /// А этим сигналом мы коректируем работу, так сказать тихий режим
    /// </summary>
    public class SetBaseHudStateSignal : SetHudStateSignal
    {
        public bool Interactable = true;

        /// <summary>
        /// Обновить состояние отображения UI панелей
        /// </summary>
        /// <param name="hudState">какие группы отобразить</param>
        public SetBaseHudStateSignal(HudState hudState) : base(hudState)
        {
        }

        /// <summary>
        /// Обновить состояние отображения UI панелей
        /// </summary>
        /// <param name="hudState">какие группы отобразить</param>
        /// <param name="isBlockHideAnother">блокировать прятание тех групп, которые не указаны в hudState</param>
        public SetBaseHudStateSignal(HudGroup @group, List<string> enabledElements = null, bool isBlockHideAnother = false, bool interactable = true) : base(@group, enabledElements, isBlockHideAnother)
        {
            Interactable = interactable;
        }
    }

    /// <summary>
    /// инициализация объекта HUD <see cref="HudController"/>>
    /// </summary>
    public class HudInitializedSignal
    {
        public readonly HudController Controller;
        public HudInitializedSignal(HudController hud)
        {
            Controller = hud;
        }
    }
    public class CloseAllWindowsSignal
    {
        public bool CloseInQueue;
    }

    /// <summary>
    /// Блокировать/разблокировать работу HudController
    /// </summary>
    public class IgnoreHideHudGroupSignal
    {
        /// <summary>
        /// Блокируем работу некоторых групп HudController
        /// </summary>
        public bool isIgnore;

        /// <summary>
        /// Указываем, какие именно группы блокируем
        /// </summary>
        public HudGroup group;
    }

    public class AddButtonToHudSidebarSignal
    {
        public GameObject button;
        public HudGroup side;
    }

    public class UIMissClickSignal { }
}