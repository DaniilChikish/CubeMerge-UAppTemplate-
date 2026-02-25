using Cysharp.Threading.Tasks;
using UApp.Core.UI.HUD;
using UApp.Core.UI.Windows.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using Zenject;

namespace UApp.Core.UI.Windows.Behaviors
{
    /// <summary>
    /// Класс, который спрячет все окна перед открытием окна, но запомнит, что они спрятаны
    /// </summary>
    public class HideOtherWindowBehaviour : PopUpWindowBehaviour
    {
        public const string Key = "HideOtherBehaviour";
        
        private readonly List<BaseWindowBehaviour> _hidenWindow = new List<BaseWindowBehaviour>();

        public override async UniTask OpenWindowAsync(WindowManagerModel model, Image fader,
            BaseWindowParams customParams, WindowMissClickEffect? missClickBehaviour, HudState hudState, Action<HudState> setHudState, Action setBaseHudState)
        {
            var openedWindowsClone = model.OpenedWindows.ToList();
            //прячем открытые окна и запоминаем что спрятали
            foreach (var item in openedWindowsClone)
            {
                if (item.behaviour.WindowController.State != WindowStatesEnum.Opened)
                    continue;
                await item.behaviour.HideAsync();
                _hidenWindow.Add(item.behaviour);
            }

            await base.OpenWindowAsync(model, fader, customParams, missClickBehaviour, hudState, setHudState, setBaseHudState);
        }

        /// <summary>
        ///
        /// isPlayCloseAnimation - проиграть анимацию закрытия окна?
        /// </summary>
        public override async UniTask CloseWindowAsync(bool isPlayCloseAnimation = true, bool showHud = true)
        {
            await base.CloseWindowAsync();
            
            //показываем спрятанные окна
            for (var i = _hidenWindow.Count - 1; i >= 0; i--)
            {
                var item = _hidenWindow[i];
                await item.ShowAsync();
            }

            _hidenWindow.Clear();
        }
    }
}