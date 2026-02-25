using UApp.Core.UI.Interfaces;
using System;
using System.Collections;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Класс-обертка для передачи любого обьекта имеющено RectTransform в качестве таргета туториала
    /// (На случай если на обьекте невозможно разместить компонент <see cref="UITutorialTarget"/>)
    /// </summary>
    public class TutorialTargetFacade : IUITutorialTarget
    {
        private MonoBehaviour _target;
        public string Key { get; private set; }

        public RectTransform Rect => transform as RectTransform;

        public Vector2 PositionOffset { get; private set; }

        public Vector2 SizeOffset { get; private set; }

        public bool IsSquare { get; private set; }

        public bool UpdatePosition { get; private set; }

        public Action OnClick { get; private set; }

        public Action OnSelect { get; private set; }
        public Action OnTouchDown { get; private set; }


        public GameObject gameObject => _target.gameObject;

        public Transform transform => _target.transform;

        public string name => gameObject.name;

        public TutorialTargetFacade(
            MonoBehaviour target,
            Action onClick = null,
            Action onSelect = null,
            bool isSquare = false,
            bool update = false) 
            : this(target, Vector2.zero, Vector2.zero, onClick, onSelect, isSquare, update)
        {

        }
        public TutorialTargetFacade(
            MonoBehaviour target,
            Vector2 positionOffset,
            Vector2 sizeOffset,
            Action onClick = null,
            Action onSelect = null,
            bool isSquare = false,
            bool update = false)
        {
            _target = target;
            PositionOffset = positionOffset;
            SizeOffset = sizeOffset;
            OnClick = onClick;
            OnSelect = onSelect;
            IsSquare = isSquare;
            UpdatePosition = update;
        }

        public void Highlight(bool enable)
        {
        }
        public int GetInstanceID()=>gameObject.GetInstanceID();

        public Coroutine StartCoroutine(IEnumerator enumerator) => _target.StartCoroutine(enumerator);

        public void StopCoroutine(Coroutine routine) => _target.StopCoroutine(routine);

        public void SetInteractable(bool enable)
        {
        }
    }
}
