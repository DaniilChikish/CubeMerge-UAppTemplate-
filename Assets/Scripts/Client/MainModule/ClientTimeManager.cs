using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UniRx;

namespace UApp.Client.Managers
{
    public class ClientTimeManager : TimeManager
    {
        public ClientTimeManager(IMainConfig mainConfig) : base(mainConfig)
        {
            MessageBroker.Default.Receive<UpdateServerTimeSignal>().Subscribe(OnUpdateServerTime);
        }
    }
}
