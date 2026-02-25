using DG.Tweening;
using UnityEngine;

namespace UApp.Core.UI.Components.Animation
{
    /// <summary>
    /// Компонент для периодического анимированного изменения состояния объекта
    /// Циклы анимаций вызываются на OnEnable и отключаются на OnDisable
    /// </summary>
    public abstract class PeriodicAnimationComponent : MonoBehaviour
    {
        protected Vector3 startPos;
        
        [Tooltip("In seconds")]
        [Space] 
        [SerializeField] protected float timeBetweenAnimationCycles = 10;
        
        protected Tween timeoutObject;
        
        protected virtual void Awake()
        {
            startPos = transform.localPosition;
        }
        
        protected void OnEnable()
        {
            StartCycle();
        }

        protected void OnDisable()
        {
            Stop();
        }

        protected abstract void StartCycle();

        protected virtual void Stop()
        {
            timeoutObject?.Kill();
        }
    }
}