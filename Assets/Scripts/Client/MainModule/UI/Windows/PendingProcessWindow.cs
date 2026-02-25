using UApp.Core.UI.Windows.Controllers;

namespace UApp.Client.UI.Windows
{
    public class PendingProcessWindow : BaseWindowController<BaseWindowParams>
    {
        public static string PrefabName => "PendingProcessWindow";

        protected override string SoundWindowOpen => "";
        protected override string SoundWindowClose => "";

    }
}