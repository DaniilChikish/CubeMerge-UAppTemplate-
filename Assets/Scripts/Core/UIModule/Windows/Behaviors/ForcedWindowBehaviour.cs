using UApp.Core.UI.Signals;

namespace UApp.Core.UI.Windows.Behaviors
{
    /// <summary>
    /// Класс, который может открыть окно поверх всех, и последующим окнам разрешает открыватся поверх себя
    /// </summary>
    public class ForcedWindowBehaviour : CloseOtherWindowBehaviour
    {
        public const string Key = "ForcedBehaviour";
        
        public override bool CanOpenOverOtherWindows => true;
        public override bool AllowOpenWindowsOver => false;

        public override void AddWindowToQueue(WindowManagerModel model, OpenWindowSignal signal)
        {
            signal.CustomParams.Weight = int.MaxValue;
            base.AddWindowToQueue(model, signal);
        }
    }
}