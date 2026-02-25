using Cysharp.Threading.Tasks;
using UApp.Core.UI.Windows.Components;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;
using Utility.Extensions;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Базовый класс для подокон.
    /// Подокно - небольшое окно открывающееся поверх основного и зависит от него. 
    /// Подокно имеет собственные анимации открытия/закрытия и кнопку закрытия.
    /// Открытие/закрытие окна с анимацией делать методом <see cref="SetActive"/>, без анимации - <see cref="GameObject.SetActive"/>
    /// </summary>
    public abstract class BaseSubwindow : MonoBehaviour
    {
        [SerializeField] private BaseWindowAnimationComponent[] _animationComponents;
        
        [HideIf(nameof(_setFewHideButtons))]
        [SerializeField] private Button _hideButton;
        
        [SerializeField] private bool _setFewHideButtons;
        [ShowIf(nameof(_setFewHideButtons))]
        [SerializeField] private Button[] _hideButtons;

        public bool IsActive => gameObject.activeSelf;
        
        protected virtual void Awake()
        {
            if (_hideButton != null)
            {
                _hideButton.onClick.RemoveAllListeners();
                _hideButton.onClick.AddListener(() => SetActive(false));
            }

            if (_hideButtons.IsNullOrEmpty()) 
                return;
            
            foreach (var btn in _hideButtons)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => SetActive(false));
            }
        }

        /// <summary>
        /// Включение/выключение подокна
        /// </summary>
        /// <param name="value"></param>
        public virtual void SetActive(bool value)
        {
            SetActiveAsync(value).Forget();
        }
        
        /// <summary>
        /// Включение/выключение подокна
        /// </summary>
        /// <param name="value"></param>
        /// <param name="currentLanguage"></param>
        public virtual async UniTask SetActiveAsync(bool value)
        {
            if (value)
            {
                gameObject.SetActive(true);
                await AnimateOpenAsync();
            }
            else
            {
                await AnimateCloseAsync();
                gameObject.SetActive(false);
            }
        }


        /// <summary>
        /// Анимация появления
        /// </summary>
        /// <returns></returns>
        protected async UniTask AnimateOpenAsync()
        {
            PlayOpenSound();
            if (_animationComponents != null && _animationComponents.Length > 0)
            {
                await UniTask.WhenAll(_animationComponents.Select(x => x.OpenAsync()));
            }
        }

        /// <summary>
        /// Анимация скрытия
        /// </summary>
        /// <returns></returns>
        protected async UniTask AnimateCloseAsync()
        {
            PlayCloseSound();
            if (_animationComponents != null && _animationComponents.Length > 0)
            {
                await UniTask.WhenAll(_animationComponents.Select(x => x.CloseAsync()));
                foreach (var animationComponent in _animationComponents)
                {
                    animationComponent.Reset();
                }
            }
        }

        protected abstract void PlayOpenSound();

        protected abstract void PlayCloseSound();
    }
}
