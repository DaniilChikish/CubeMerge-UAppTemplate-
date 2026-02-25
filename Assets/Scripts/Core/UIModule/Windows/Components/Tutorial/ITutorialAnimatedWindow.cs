using Cysharp.Threading.Tasks;

namespace UApp.Core.UI.Windows.Components
{
    public interface ITutorialAnimatedWindow
    {
        UniTask AnimateState(int state);
    }
}
