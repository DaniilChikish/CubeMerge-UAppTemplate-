using UApp.Core.UI.Signals;
using UniRx;

namespace UApp.Core.UI.Windows.Behaviors
{
    /// <summary>
    /// Поведение при котором если любое окно добавится в очередь когда это открыто то оно закроется
    /// </summary>
    public class CowardlyWindowBehaviour : BaseWindowBehaviour
    {
        public const string Key = "CowardlyBehaviour";
        protected override void OtherWindowAddedToQueue()
        {
            base.OtherWindowAddedToQueue();
            MessageBroker.Default.Publish(new CloseWindowSignal(_windowName));
        }
    }
}