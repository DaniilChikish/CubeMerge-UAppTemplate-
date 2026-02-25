using Cysharp.Threading.Tasks;
using UApp.Core.UI.HUD;
using UApp.Core.UI.Windows.Controllers;
using System;
using UnityEngine.UI;
using Zenject;

namespace UApp.Core.UI.Windows.Behaviors
{
    /// <summary>
    /// Класс, который закроет все окна перед открытием окна
    /// </summary>
    public class CloseOtherWindowBehaviour : PopUpWindowBehaviour
    {
        public const string Key = "CloseOtherBehaviour";
        public override async UniTask OpenWindowAsync(WindowManagerModel model, Image fader,
            BaseWindowParams customParams, WindowMissClickEffect? missClickBehaviour, HudState hudState, Action<HudState> setHudState, Action setBaseHudState)
        {
            //закрываем уже открытые окна перед открытым
            for (var i = model.OpenedWindows.Count - 1; i >= 0; i--)
            {
                var item = model.OpenedWindows[i];
                await item.behaviour.CloseWindowAsync();
            }

            model.OpenedWindows.Clear();

            await base.OpenWindowAsync(model, fader, customParams, missClickBehaviour, hudState, setHudState, setBaseHudState);
        }
    }
}