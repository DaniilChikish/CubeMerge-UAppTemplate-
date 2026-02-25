using UApp.Core.Main.Signals;
using UApp.Core.UI.Signals;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;

namespace UApp.Core.UI.HUD
{
    /// <summary>
    /// Контроллер хада накидываем на обьект HUDа.
    /// Для каждой сцены свой HUD.
    /// Состояние HUDа передаем черз <see cref="SetHudStateSignal"/>, параметром идет класс <see cref="HudState"/>
    ///     Параметры приходять с сигнала открытия окна <see cref="OpenWindowSignal"/>, если их там нет тогда идут из префаба окна
    ///     Сигнал тригерит <see cref="BaseWindowBehaviour"/>.
    /// Дефолтное состояние HUDа - видно все группы. Состояние видно все задаем через обратное состояние от не видно ничего оператором ~ пример "~HudGroup.None"
    /// </summary>
    public abstract class HudController : MonoBehaviour
    {
        private BaseHudGroup[] _hudElements;
        private bool _isIgnore;
        /// <summary>
        /// Игрор лист групп, которые нельзя прятать
        /// </summary>
        private List<HudGroup> _ignoreHideList = new List<HudGroup>();

        public static HudController Instance { get; private set; }

        protected virtual void Awake()
        {
            Instance = this;
            _hudElements = GetComponentsInChildren<BaseHudGroup>(true);
        }

        protected virtual void Start()
        {
            Subscribe();
            foreach (var element in _hudElements)
                element.Hide(null, false, 0);

            MessageBroker.Default.Publish(new HudInitializedSignal(this));
        }

        private void Subscribe()
        {
            MessageBroker.Default.Receive<SetHudStateSignal>().Subscribe(OnSetHudStateSignal).AddTo(this);
            MessageBroker.Default.Receive<SetBaseHudStateSignal>().Subscribe(OnSetBaseHudStateSignal).AddTo(this);
            MessageBroker.Default.Receive<IgnoreHideHudGroupSignal>().Subscribe(OnIgnoreHideHudGroup).AddTo(this);
        }

        /// <summary>
        /// Реагируем на сигнал блокировки/разблокировки работы HudController
        /// </summary>
        private void OnIgnoreHideHudGroup(IgnoreHideHudGroupSignal hudGroupSignalData)
        {
            _isIgnore = hudGroupSignalData.isIgnore;

            if (!_isIgnore)
            {
                _ignoreHideList.Clear();        // если не нужно больше блокировать Hud, то чистим игнор лист
            }
            else
            {
                _ignoreHideList.Add(hudGroupSignalData.group);    // добавить групу с игнор лист
            }
        }

        private void OnSetHudStateSignal(SetHudStateSignal signal)
        {
            SetHudState(signal.HudState, signal.Delay, true);
        }
        private void OnSetBaseHudStateSignal(SetBaseHudStateSignal signal)
        {
            SetHudState(signal.HudState, signal.Delay, signal.Interactable);
        }
        private void SetHudState(HudState hudState, float delay, bool interactable)
        {
            foreach (var element in _hudElements)
            {
                if (hudState.enabledGroup.HasFlag(element.group))
                {
                    element.Show(interactable);
                }
                else
                {
                    if (_ignoreHideList.Contains(element.group))
                    { // если группа находится в игнор листе, то ее прятать нельзя
                        continue;
                    }

                    if (hudState.isBlockHideAnother)
                    {            // в параметрах сигнала указано, что прятать открытые групы не нужно
                        continue;
                    }

                    element.Hide(hudState.enabledElements, true, delay);
                }
            }
        }
    }

    [Serializable]
    public class HudState
    {
        /// <summary>
        /// Какие группы включены
        /// </summary>
        public HudGroup enabledGroup;
        /// <summary>
        /// Какие элементы включены, даже если группа в которой эти элементы отключена эти элементы включены
        /// Названия элементов должны быть уникальны в пределах одного HUDа
        /// </summary>
        public List<string> enabledElements;

        /// <summary>
        /// Блокировать прятанье тех групп, которые не указаны в enabledGroup ?
        /// </summary>
        public bool isBlockHideAnother;
        public HudState() { }
        public HudState(HudGroup group)
        {
            enabledGroup = group;
        }
    }

    [Flags]
    public enum HudGroup
    {
        None = 0,
        Top = 1,
        Bottom = 2,
        Left = 4,
        Right = 8,
        TopLeft = 16,
        Soft = 32,
        Hard = 64,
        BottomLeft = 128,
        BottomRight = 256,
        BottomRightSecond = 512
    }
}