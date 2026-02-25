using Cysharp.Threading.Tasks;
using UApp.Core.UI.HUD;
using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Controllers;
using System;
using UnityEngine.UI;
using Utility.Extensions.Json;
using UniRx;

namespace UApp.Core.UI.Windows.Behaviors
{
    /// <summary>
    /// Поведение окна которое если не закрыть то оно закрывается само
    ///     через время указанное dictionary <see cref="BaseWindowParams.SpecialOptions"/> под ключем DelayClose  
    /// </summary>
    public class AutoCloseWindowBehaviour : BaseWindowBehaviour
    {
        public const string Key = "AutoCloseBehaviour";
        public override bool CanOpenOverOtherWindows => true;

        public override async UniTask OpenWindowAsync(WindowManagerModel model, Image fader,
            BaseWindowParams customParams, WindowMissClickEffect? missClickBehaviour, HudState hudState, Action<HudState> setHudState, Action setBaseHudState)
        {
            await base.OpenWindowAsync(model, fader, customParams, missClickBehaviour, hudState, setHudState, setBaseHudState);
            DelayClose(customParams);
        }

        private async void DelayClose(BaseWindowParams customParams)
        {
            if (customParams.SpecialOptions.ContainsKey("DelayClose"))
            {
                var delay = customParams.SpecialOptions.GetJsonValue<int>("DelayClose");
                await UniTask.Delay(TimeSpan.FromSeconds(delay));
            }
            else
            {
                await UniTask.Delay(TimeSpan.FromSeconds(1));
            }

            MessageBroker.Default.Publish(new CloseWindowSignal(_windowName));
        }
    }
}