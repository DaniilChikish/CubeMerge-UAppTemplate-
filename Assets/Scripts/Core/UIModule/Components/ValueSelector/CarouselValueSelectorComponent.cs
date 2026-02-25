using System;
using Cysharp.Threading.Tasks;
using ModestTree;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components.ValueSelector
{
    /// <summary>
    /// Компонент выбирает значение заданного типа путем листания в обе стороны, опционально зацикленно.
    /// </summary>
    public abstract class CarouselValueSelectorComponent<T> : MonoBehaviour
    {
        [SerializeField] private Button _decreaseButton;
        [SerializeField] private Button _increaseButton;
        [SerializeField] private bool _isLoop = true;

        protected T[] values;
        public T CurrentValue { get; protected set; }
        public int CurrentIndex { get; private set; }

        public Action ButtonClicked;

        private Action<T, int> _valueChanged;
        private DisabledButtonComponent _increaseButtonDisableComponent;
        private DisabledButtonComponent _decreaseButtonDisableComponent;
        private bool _initialized;

        protected virtual void Awake()
        {
            if (_decreaseButton)
            {
                _decreaseButton.onClick.AddListener(DecreaseValue);
                _decreaseButtonDisableComponent = _decreaseButton.GetComponent<DisabledButtonComponent>();
            }
            
            if (_increaseButton)
            {
                _increaseButton.onClick.AddListener(IncreaseValue);
                _increaseButtonDisableComponent = _increaseButton.GetComponent<DisabledButtonComponent>();
            }

            _initialized = true;
        }

        public void InitValues(T[] values, int indexOfDefaultValue = 0)
        {
            InitValuesInternal(values, indexOfDefaultValue);
        }

        public void InitValues(T[] values, Action<T, int> valueChangedCallback, int indexOfDefaultValue = 0)
        {
            _valueChanged = valueChangedCallback;
            InitValuesInternal(values, indexOfDefaultValue);
        }

        protected async void InitValuesInternal(T[] values, int indexOfDefaultValue)
        {
            this.values = values;
            if(values == null || values.Length == 0)
                return;

            await UniTask.WaitUntil(() => _initialized);
            
            CurrentIndex = indexOfDefaultValue;
            
            if (!_isLoop)
            {
                if (CurrentIndex == 0 && _decreaseButtonDisableComponent)
                {
                    _decreaseButtonDisableComponent.enabled = true;
                    if (_increaseButtonDisableComponent)
                        _increaseButtonDisableComponent.enabled = false;
                }

                if (CurrentIndex == values.Length - 1 && _increaseButtonDisableComponent)
                {
                    _increaseButtonDisableComponent.enabled = true;
                    if (_decreaseButtonDisableComponent)
                        _decreaseButtonDisableComponent.enabled = false;
                }
            }
            UpdateValue();
        }

        public T[] GetValues() => values;

        protected void DecreaseValue()
        {
            if(values == null || values.Length == 0)
                return;
            
            if(_increaseButtonDisableComponent && _increaseButtonDisableComponent.enabled)
                _increaseButtonDisableComponent.enabled = false;
            
            if (!_isLoop)
            {
                if (_decreaseButtonDisableComponent && CurrentIndex == 1)
                    _decreaseButtonDisableComponent.enabled = true;
                if(CurrentIndex == 0)
                    return;
            }
            
            CurrentIndex--;
            //Debug.Log($"Test selector DecreaseValue > {CurrentIndex}");
            UpdateValue();
            ButtonClicked?.Invoke();
        }

        protected void IncreaseValue()
        {
            if(values == null || values.Length == 0)
                return;

            if(_decreaseButtonDisableComponent && _decreaseButtonDisableComponent.enabled)
                _decreaseButtonDisableComponent.enabled = false;
            
            if (!_isLoop)
            {
                if (_increaseButtonDisableComponent && CurrentIndex == values.Length - 2)
                    _increaseButtonDisableComponent.enabled = true;
                if(CurrentIndex == values.Length - 1)
                    return;
            }
            
            CurrentIndex++;
            //Debug.Log($"Test selector IncreaseValue > {CurrentIndex}");
            UpdateValue();
            ButtonClicked?.Invoke();
        }

        public void SetValue(T value)
        {
            CurrentIndex = values.IndexOf(value);
            UpdateValue();
        }
        
        protected void UpdateValue()
        {
            if (CurrentIndex >= values.Length)
                CurrentIndex = 0;
            if (CurrentIndex < 0)
                CurrentIndex = values.Length - 1;
            
            CurrentValue = values[CurrentIndex];
            Display();
            _valueChanged?.Invoke(CurrentValue, CurrentIndex);
        }

        /// <summary>
        /// Визуализация, если необходима, определяется в наследниках
        /// </summary>
        protected virtual void Display() { }
    }
}