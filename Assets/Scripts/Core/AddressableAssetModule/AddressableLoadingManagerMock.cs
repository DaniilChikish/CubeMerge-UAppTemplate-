using Cysharp.Threading.Tasks;
using UApp.Core.Main;

namespace UApp.Client.Managers
{
    /// <summary>
    /// Менеджер отвечает за догрузку аддрессаблов
    /// </summary>
    public class AddressableLoadingManagerMock : BaseAsyncBootable, IAddressableLoadingManager
    {
        private float _loadingProgress;
        private float _downloadSizeMb;

        public override float GetLoadingProgress()
        {
            return _loadingProgress;
        }

        public float LoadedMb()
        {
            return _downloadSizeMb * _loadingProgress;
        }

        public override async UniTask InitializeAsync()
        {
            await UniTask.Delay(1000);
        }
    }
}