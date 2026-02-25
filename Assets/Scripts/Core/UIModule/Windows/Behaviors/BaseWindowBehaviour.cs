using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Linq;
using UApp.Core.UI.HUD;
using UApp.Core.UI.Interfaces;
using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Controllers;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.Behaviors
{
    /// <summary>
    /// Класс который определяет как взаимодействует окно (при открытии закрытии) с другими окнами. И управляет фейдерами
    /// Один экземпляр этого класса на один цикл окна (от окрытия до закрытия)
    /// </summary>
    public abstract class BaseWindowBehaviour
    {
        public IWindowController WindowController;
        private WindowManagerModel _model;
        private Image _fader;
        protected string _windowName;

        /// <summary>
        /// Тело твина открытия/закрытия
        /// </summary>
        private Tween bodyTween;

        private const float _durationShow = 0.3f;
        private const float _durationHide = 0.3f;
        private const float _targetAlphaHide = 0.65f;

        /// <summary>
        /// Состояние HUDа для этого окна
        /// </summary>
        private HudState _hudState;
        private Action<HudState> _setHudState;
        private Action _setBaseHudState;

        /// <summary>
        /// Можно ли открыть окно поверх других
        /// </summary>
        public virtual bool CanOpenOverOtherWindows { get; } = false;

        /// <summary>
        /// Можно ли открывать окна поверх этого окна
        /// </summary>
        public virtual bool AllowOpenWindowsOver { get; } = true;

        public virtual void AddWindowToQueue(WindowManagerModel model, OpenWindowSignal signal)
        {
            _windowName = signal.WindowName;

            var data = new QueueItem
            {
                CustomParams = signal.CustomParams,
                Weight = signal.CustomParams.Weight,
                WindowName = signal.WindowName,
                WindowBehaviour = this,
                MissClickBehaviour = signal.CustomParams.MissClickBehaviour,
                HudState = signal.CustomParams.HudState
            };

            if (model.WindowQueue.Count > 0)
            {
                for (var i = 0; i < model.WindowQueue.Count; i++)
                {
                    if (model.WindowQueue[i].Weight >= signal.CustomParams.Weight)
                        continue;

                    model.WindowQueue.Insert(i, data);
                    return;
                }

                model.WindowQueue.Add(data);
            }
            else
            {
                model.WindowQueue.Add(data);
            }

            foreach (var openedWindow in model.OpenedWindows)
            {
                openedWindow.behaviour.OtherWindowAddedToQueue();
            }
        }

        /// <summary>
        /// Делаем что то перед открытием окна и потом открываем окно
        /// </summary>
        /// <param name="model">Модель с другими окнами для взаимодействия с ними</param>
        /// <param name="fader">Фейдер для окна от этой модели</param>
        /// <param name="customParams">Параметры для окна</param>
        /// <param name="missClickBehaviour">Поведение окна при клике мимо него</param>
        /// <param name="hudState">Какое будет состояние хада. Какие елементы будет видно при открытом окне</param>
        /// <returns></returns>
        public virtual async UniTask OpenWindowAsync(WindowManagerModel model, Image fader,
            BaseWindowParams customParams, WindowMissClickEffect? missClickBehaviour, HudState hudState, Action<HudState> setHudState, Action setBaseHudState)
        {
            _model = model;
            _fader = fader;
            _hudState = hudState ?? WindowController.HudState;
            _setHudState = setHudState;
            _setBaseHudState = setBaseHudState;
            ShowFader();
            if (model.OpenedWindows.Count > 0)
            {
                // если отключен показ фейдера открываемого окна, то не нужно скрывать фейдер окна, находящегося под ним
                if (WindowController.DisableDefaultFader == false)
                    model.OpenedWindows.Last().behaviour.WindowOpenedOver();
            }
            _setHudState(_hudState);
            await WindowController.OpenAsync(customParams, missClickBehaviour);
        }

        /// <summary>
        /// Делаем что то перед закрытием окна и потом закрываем окно
        /// isPlayCloseAnimation - проиграть анимацию закрытия окна?
        /// </summary>
        public virtual async UniTask CloseWindowAsync(bool isPlayCloseAnimation = true, bool showHud = true)
        {
            if (WindowController.State == WindowStatesEnum.Closing)
                return;
            
            HideFader(true);
            //при закритии окна возвращаем состояние HUDа к состоянию которое задано в окне под этим.
            //если это последнее окно тогда состояние HUDа устанавливаем в базовое ~HudGroup.None
            var opened = _model.OpenedWindows
                .Where(w => w.behaviour.WindowController.State != WindowStatesEnum.Closing)
                .ToList();

            if (opened.Count > 1 && opened.Last().behaviour == this)
            {
                var bottomWindow = opened[opened.Count - 2].behaviour;
                bottomWindow.TopWindowClosed();
                if (showHud) _setHudState(bottomWindow._hudState);
            }

            await WindowController.ProcessClose(isPlayCloseAnimation);

            opened = _model.OpenedWindows
                .Where(w => w.behaviour.WindowController.State != WindowStatesEnum.Closing && w.behaviour.WindowController.State != WindowStatesEnum.Closed)
                .ToList(); 
            
            if (opened.Count > 0)//есть ли окна кроме этого
            {
                //делаем что то только если это было самое верхнее окно
                if (opened.Last().behaviour == this)
                {
                    var bottomWindow = opened[opened.Count - 2].behaviour;
                    if (showHud) _setHudState(bottomWindow._hudState);
                }
            }
            else
            {
                if (_model.WindowQueue.Count == 0 && showHud)
                {
                    await UniTask.Delay(200);
                    _setBaseHudState();
                }
            }
        }

        /// <summary>
        /// Скрыть это окно
        /// </summary>
        /// <returns></returns>
        public virtual async UniTask HideAsync()
        {
            HideFader(false);
            await WindowController.HideAsync();
        }

        /// <summary>
        /// Показать это окно
        /// </summary>
        /// <returns></returns>
        public virtual async UniTask ShowAsync()
        {
            ShowFader();
            await WindowController.ShowAsync();
        }

        /// <summary>
        /// Другоe окно добавилось в очередь
        /// </summary>
        protected virtual void OtherWindowAddedToQueue()
        {

        }

        /// <summary>
        /// Открылось окно поверх этого
        /// </summary>
        protected virtual void WindowOpenedOver()
        {
            HideFader(false);
        }

        /// <summary>
        /// Окно что было открыто поверх этого закрылось
        /// </summary>
        protected virtual void TopWindowClosed()
        {
            ShowFader();
        }

        /// <summary>
        /// Затемнить фейдер
        /// </summary>
        private void ShowFader()
        {
            if (_fader == null)
                return;

            TryKillTween();
            _fader.gameObject.SetActive(true);
            bodyTween = _fader.DOColor(new Color(0, 0, 0, _targetAlphaHide), _durationShow);
        }

        /// <summary>
        /// Обесцветить фердер
        /// </summary>
        /// <param name="releaseFader">после анимации отключаем фейдер что бы венруть его в пулл</param>
        private void HideFader(bool releaseFader)
        {
            if (_fader == null)
                return;

            TryKillTween();
            bodyTween = _fader.DOColor(Color.clear, _durationHide);
            if (releaseFader)
                bodyTween.OnComplete(() => _fader.gameObject.SetActive(false));
        }

        private void TryKillTween()
        {
            if (bodyTween != null)
                bodyTween.Kill();
        }
    }
}