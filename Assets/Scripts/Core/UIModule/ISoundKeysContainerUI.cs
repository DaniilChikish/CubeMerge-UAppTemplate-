using UApp.Core.Main.Interfaces;

namespace UApp.Core.UI
{
    public interface ISoundKeysContainerUI : ISoundKeysContainer
    {
        string WindowOpen { get; }
        string WindowClose { get; }
        string ButtonPress { get; }
        string GetSpentMaterialSound(string itemId);
    }
}
