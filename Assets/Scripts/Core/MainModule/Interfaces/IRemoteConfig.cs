using System;

namespace UApp.Core.Main.Interfaces
{
    public interface IRemoteConfig : IAsyncBootable
    {
        string GetString(string key);
        Version GetVersion(string key);
        bool GetBoolean(string key);
    }
}