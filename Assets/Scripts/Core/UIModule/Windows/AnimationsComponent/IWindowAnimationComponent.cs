using Cysharp.Threading.Tasks;

namespace UApp.Core.UI.Windows.Components
{
    interface IWindowAnimationComponent
    {
        UniTask OpenAsync();
        UniTask CloseAsync(bool disable = false);
        void Reset();
    }
}
