using UApp.Core.Main.Interfaces;
using UApp.Core.UI.Windows;
using Zenject;

namespace UApp.Client.UI.Windows
{
    public class EditorWindowManager : WindowManager
    {
        public EditorWindowManager(DiContainer diContainer, IAssetService assetService, IGameManager gameManager) : base(diContainer, assetService, gameManager)
        {
        }

        protected override void CreateModel(DiContainer diContainer, IAssetService assetService)
        {
            _model = new EditorWindowManagerModel(diContainer, assetService);
        }
    }
}