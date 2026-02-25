using System.Collections;
using UnityEngine;

namespace UApp.Core.Main.Interfaces
{
    public interface IMonoBehaviour : IUnityObject
    {
        GameObject gameObject { get; }
        Transform transform { get; }
        Coroutine StartCoroutine(IEnumerator enumerator);
        void StopCoroutine(Coroutine routine);
    }
}