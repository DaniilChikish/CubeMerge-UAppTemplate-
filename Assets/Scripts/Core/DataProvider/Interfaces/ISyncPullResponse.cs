using System.Collections.Generic;

namespace UApp.Core.DataModels.Interfaces
{
    public interface ISyncPullResponse
    {
        Dictionary<string, object> PrivateData { get; }
    }
}