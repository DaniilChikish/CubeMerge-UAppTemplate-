using System;
using UApp.Core.UI.Interfaces;
using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Behaviors;
using UApp.Core.UI.Windows.Controllers;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Client.UI.Windows
{
    public class TutorialHighliteWindowController : BaseWindowController<TutorialHighliteWindowController.Params>
    {
        public static string Prefab => "TutorialHighliteWindow";
        [SerializeField] private RectTransform _highlite;
        [SerializeField] private Button _button;
        private IDisposable _subscription;
        private Transform _realParent;

        public override void Initialize()
        {
            base.Initialize();
            _button.onClick.AddListener(OnButtonClick);
        }

        private void OnWindowOpenSignal(OpenWindowSignal signal)
        {
            if (signal.WindowName == Prefab)
            {
                _params = signal.CustomParams;
                SetHighlite();
            }
        }

        protected override void BeforeOpenHook()
        {
            base.BeforeOpenHook();
            _subscription = MessageBroker.Default.Receive<OpenWindowSignal>().Subscribe(OnWindowOpenSignal);
            _realParent = _highlite.parent;
            SetHighlite();
        }
        private void SetHighlite()
        {
            _highlite.SetParent(CustomParams.TargetElement.Rect.parent);
            _highlite.sizeDelta = CustomParams.TargetElement.Rect.sizeDelta;
            _highlite.anchorMin = CustomParams.TargetElement.Rect.anchorMin;
            _highlite.anchorMax = CustomParams.TargetElement.Rect.anchorMax;
            _highlite.pivot = CustomParams.TargetElement.Rect.pivot;
            _highlite.position = CustomParams.TargetElement.Rect.position;
        } 
        private void OnButtonClick()
        {
            if (CustomParams.CallRealAction)
            {
                CustomParams.TargetElement.OnClick.Invoke();
            }
            if (CustomParams.OnClickAction!=null)
            {
                CustomParams.OnClickAction.Invoke();
            }
        }
        protected override void BeforeCloseHook()
        {
            _highlite.SetParent(_realParent);
            base.BeforeCloseHook();
            _subscription.Dispose();
        }
        public class Params : BaseWindowParams
        {
            public IUITutorialTarget TargetElement;
            public bool CallRealAction;
            public Action OnClickAction;
            public Params()
            {
                WindowBehaviourType = typeof(PopUpWindowBehaviour);
            }
        }
    }
}
