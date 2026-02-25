using UApp.Core.Main.Interfaces;
using UnityEngine;

namespace UApp.Core.Locits
{
    public interface ILockitsManager : IAsyncBootable
    {
        SystemLanguage CurrentSystemLanguage { get; }
        string CurrentLanguage { get; set; }
        bool ShowKeys { get; }

        string Translate(string localeKey, params string[] p);
    }
}
