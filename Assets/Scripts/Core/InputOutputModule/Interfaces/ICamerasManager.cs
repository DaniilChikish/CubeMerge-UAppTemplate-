using UApp.Core.InputOutput.Interfaces;
using UnityEngine;

namespace UApp.Core.Main.Interfaces
{
    public interface ICamerasManager : IBaseCamerasManager
    {
        void SubstituteCamera(ICameraController controller);
    }
}
