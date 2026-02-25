using System.Collections.Generic;

namespace UApp.Core.DataModels.Interfaces
{
    public interface ISyncPushResponse
    {
        Dictionary<string, List<string>> Data { get; }
    }
}