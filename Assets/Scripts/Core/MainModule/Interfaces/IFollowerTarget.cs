using UnityEngine;

namespace UApp.Core.Main.Interfaces
{
    /// <summary>
    /// Интерфейс для слежения (перемещения) некого фолловера за неким таргетом
    /// </summary>
    public interface IFollowerTarget
    {
        void SetFollowing(Transform follower, Transform target, bool isStartFollowing = true);
        void StopFollowing();
    }
}