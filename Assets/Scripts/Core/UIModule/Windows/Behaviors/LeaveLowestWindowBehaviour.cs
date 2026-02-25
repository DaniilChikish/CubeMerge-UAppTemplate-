using Cysharp.Threading.Tasks;
using UApp.Core.UI.HUD;
using UApp.Core.UI.Windows.Controllers;
using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Core.UI.Windows.Behaviors
{
    /// <summary>
    /// Поведение окна, что закрывает все окна, кроме нижнего (самого первого открытого), которое прячется, 
    /// !!! только при условии, что открыто больше одного окна !!!
    /// При закрытии откроет обратно нижнее окно
    ///
    /// Если открыто только одно окно - оно будет закрыто
    /// </summary>
    public class LeaveLowestWindowBehaviour : PopUpWindowBehaviour
    {
        public const string Key = "LeaveLowestBehaviour";
        private BaseWindowBehaviour _lowestWindow;

        public override async UniTask OpenWindowAsync(WindowManagerModel model, Image fader,
            BaseWindowParams customParams, WindowMissClickEffect? missClickBehaviour, HudState hudState, Action<HudState> setHudState, Action setBaseHudState)
        {
            if (model.OpenedWindows.Count <= 0)
            {
                Debug.LogError("Так лучше не делать");
            }

            else if (model.OpenedWindows.Count == 1)
            {
                // Открыто только одно окно, закрываем его.
                // Впоследствии оно открыто не будет
                var item = model.OpenedWindows[0];
                item.behaviour.WindowController.FireClose();
            }
            else
            {
                // Открыто несколько окон, закроем все, кроме самого нижнего.
                // Впоследствии это нижнее окно будет открыто обратно
                for (var i = model.OpenedWindows.Count - 1; i >= 0; i--)
                {
                    if (i == 0)
                    {
                        _lowestWindow = model.OpenedWindows[i].behaviour;
                        await _lowestWindow.HideAsync();
                        continue;
                    }

                    // закрываем промежуточное окно
                    var item = model.OpenedWindows[i];
                    item.behaviour.WindowController.FireClose();
                }
            }

            await base.OpenWindowAsync(model, fader, customParams, missClickBehaviour, hudState, setHudState, setBaseHudState);
        }

        /// <summary>
        /// При закрытии текущего окна откроем обратно самое нижнее окно <see cref="_lowestWindow"/>
        /// </summary>
        /// <param name="isPlayCloseAnimation"></param>
        /// <param name="showHud"></param>
        /// <returns></returns>
        public override async UniTask CloseWindowAsync(bool isPlayCloseAnimation = true, bool showHud = true)
        {
            await base.CloseWindowAsync(true, showHud);

            if (_lowestWindow != null)
            {
                await _lowestWindow.ShowAsync();
                _lowestWindow = null;
            }
        }
    }
}