namespace UApp.Core.UI.Windows.Behaviors
{
    /// <summary>
    /// Класс, который откроет текущее окно поверх всех остальных окон
    /// </summary>
    public class PopUpWindowBehaviour : BaseWindowBehaviour
    {
        public const string Key = "PopUpBehaviour";
        public override bool CanOpenOverOtherWindows => true;
    }
}