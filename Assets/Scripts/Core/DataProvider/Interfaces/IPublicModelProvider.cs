using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;

namespace UApp.Core.DataModels.Interfaces
{
    public interface IPublicModelProvider : IAsyncBootable
    {
        void ParseDataFromPull(Dictionary<string, object> superdata);
        void MergeDataFromPull(ISuperPublicScheme superdata);
        T Get<T>() where T : class, IPublicModel;
        IPublicModel Get(string key);
        DateTime GetLastUpdateTime();
    }
}
