using System.Collections;
using NaughtyAttributes;
using UnityEngine;

namespace UApp.Core.UI.Components.Animation
{
    public abstract class BaseStaticAnimationComponent : MonoBehaviour
    {
        [SerializeField] bool _auto;
        private Coroutine _routine;

        public void StartHook()
        {
            StartAnim();
        }
        public void StopHook()
        {
            StopAnim();
        }
        protected virtual void OnEnable()
        {
            if (_auto) StartAnim();
        }
        protected virtual void OnDisable()
        {
            if (_auto) StopAnim();
        }
        protected abstract IEnumerator MainRoutine();

        [Button]
        private void StartAnim()
        {
            _routine = StartCoroutine(MainRoutine());

        }
        [Button]
        private void StopAnim()
        {
            if (_routine != null)
                StopCoroutine(_routine);
        }
        
        public void StartAnimBack()
        {
            _routine = StartCoroutine(MainRoutine());

        }
        public void StopAnimBack()
        {
            if (_routine != null)
                StopCoroutine(_routine);
        }
    }
}
