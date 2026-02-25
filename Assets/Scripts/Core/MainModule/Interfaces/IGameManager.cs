using System.Collections;
using UnityEngine;

namespace UApp.Core.Main.Interfaces
{
    public interface IGameManager
    {
        public MonoBehaviour CorutoneRunner { get; }
        // GameState GameState { get; }
        //
        // Сводка:
        //     Starts a Coroutine.
        //
        // Параметры:
        //   routine:
        public Coroutine StartCoroutine(IEnumerator routine);
        //
        // Сводка:
        //     Stops the first coroutine named methodName, or the coroutine stored in routine
        //     running on this behaviour.
        //
        // Параметры:
        //   methodName:
        //     Name of coroutine.
        //
        //   routine:
        //     Name of the function in code, including coroutines.
        public void StopCoroutine(IEnumerator routine);
        //
        // Сводка:
        //     Stops the first coroutine named methodName, or the coroutine stored in routine
        //     running on this behaviour.
        //
        // Параметры:
        //   methodName:
        //     Name of coroutine.
        //
        //   routine:
        //     Name of the function in code, including coroutines.
        public void StopCoroutine(Coroutine routine);
        //
        // Сводка:
        //     Stops all coroutines running on this behaviour.
        public void StopAllCoroutines();
    }
}