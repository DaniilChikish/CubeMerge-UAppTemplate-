using Cysharp.Threading.Tasks;

namespace UApp.Core.Main.Interfaces
{
    public interface IInitializableMono : IMonoBehaviour
    {
        public void Initialize();
        public UniTask InitializeAsync();
        public void Dispose();
    }
}
