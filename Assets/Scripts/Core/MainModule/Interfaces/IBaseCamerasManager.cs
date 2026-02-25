using UnityEngine;

namespace UApp.Core.Main.Interfaces
{
    public interface IBaseCamerasManager
    {
        Camera CurrentCamera { get; }
        void AddExtraCamera(string id, string path);
        void RemoveExtraCamera();
    }
}