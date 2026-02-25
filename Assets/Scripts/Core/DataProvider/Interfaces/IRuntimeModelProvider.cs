using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using System.Collections.Generic;

namespace UApp.Core.DataModels.Interfaces
{
    public interface IRuntimeModelProvider : IAsyncBootable
    {
        T Get<T>() where T : class, IRuntimeModel;
        List<T> GetAll<T>() where T : class;
        void Set<T>(T item) where T : class, IRuntimeModel;
        Dictionary<string, Dictionary<string, object>> GetChangedDataToPush(List<string> filter = null);
        Dictionary<string, Dictionary<string, object>> GetAllDataToPush();
        void ChangesPushed(Dictionary<string, List<string>> data);
        UniTask MergeDataFromPull(Dictionary<string, object> data);
    }
}
