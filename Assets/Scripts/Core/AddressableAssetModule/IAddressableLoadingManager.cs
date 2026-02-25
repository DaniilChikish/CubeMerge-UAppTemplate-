using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;

namespace UApp.Client.Managers
{
    public interface IAddressableLoadingManager : IAsyncBootable
    {
        float LoadedMb();
    }
}
