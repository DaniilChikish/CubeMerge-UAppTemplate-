using UApp.Core.UI.Windows;
using NaughtyAttributes;
using System.Collections;
using UnityEngine;

namespace UApp.Client.UI.Windows
{
    public class PendingProcessSubwindow : Subwindow
    {
        [SerializeField] private Transform _rotor;
        [SerializeField] private float _rate;
        private Coroutine _routine;

        public override void SetActive(bool value)
        {
            base.SetActive(value);

            if (_routine != null)
                StopCoroutine(_routine);
            if (value)
            {
                _routine = StartCoroutine(RotorRoutine(_rate));
            }
        }

        protected IEnumerator RotorRoutine(float rate)
        {
            do
            {
                yield return new WaitForSeconds(1f / rate);
                _rotor.Rotate(Vector3.forward, -45);
            } while (this.isActiveAndEnabled);
        }
        [Button]
        public void StartAnim()
        {
            _routine = StartCoroutine(RotorRoutine(_rate));
        }
    }
}
