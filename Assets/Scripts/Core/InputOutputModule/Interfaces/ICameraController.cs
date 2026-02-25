using UApp.Core.Main.Interfaces;
using UnityEngine;

namespace UApp.Core.InputOutput.Interfaces
{
    public interface ICameraController : IMonoBehaviour
    {
        ICameraSettings CameraSettings { get; }
        Bounds TransitionBounds {  get; }
        Camera Camera { get; }
        void AddListeners();
        void DisposeSubscriptions();
    }
}
