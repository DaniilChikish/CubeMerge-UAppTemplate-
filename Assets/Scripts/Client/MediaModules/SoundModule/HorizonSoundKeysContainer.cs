using UApp.Core.Main.Interfaces;
using UApp.Core.UI;
using System.Collections.Generic;

namespace UApp.Client.Media
{
    public class HorizonSoundKeysContainer : ISoundKeysContainer, ISoundKeysContainerUI
    {
        public bool IsReady => true;
        public string WindowOpen => "WindowOpen";

        public string WindowClose => "WindowClose";

        public string ButtonPress => "ButtonPress";

        public string StartJingle => "";

        public string GetSpentMaterialSound(string itemId)
        {
            return "";
        }
    }
}