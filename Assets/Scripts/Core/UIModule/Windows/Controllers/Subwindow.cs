using Cysharp.Threading.Tasks;
using UApp.Core.UI.Windows.Components;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;
using Utility.Extensions;
using Zenject;

namespace UApp.Core.UI.Windows
{
    /// <summary>
    /// Базовый класс для подокон.
    /// Подокно - небольшое окно открывающееся поверх основного и зависит от него. 
    /// Подокно имеет собственные анимации открытия/закрытия и кнопку закрытия.
    /// Открытие/закрытие окна с анимацией делать методом <see cref="SetActive"/>, без анимации - <see cref="GameObject.SetActive"/>
    /// </summary>
    public class Subwindow : MonoBehaviour
    {
        [SerializeField] private BaseWindowAnimationComponent[] _animationComponents;

        [HideIf(nameof(_setFewHideButtons))]
        [SerializeField] private Button _hideButton;

        [SerializeField] private bool _setFewHideButtons;
        [ShowIf(nameof(_setFewHideButtons))]
        [SerializeField] private Button[] _hideButtons;

        [SerializeField] private bool _setActiveGameobject = true;

        protected IUISoundAdapter soundAdapter;
        private bool _active;
        public bool IsActive => _active && gameObject.activeSelf;

        /// <summary>
        /// Свойство ответственное за проигрывание звука при открытии окна
        /// </summary>
        protected virtual string SoundWindowOpen => ((ISoundKeysContainerUI)soundAdapter.SoundKeys).WindowOpen;

        /// <summary>
        /// Свойство ответственное за проигрывание звука при закрытии окна
        /// </summary>
        protected virtual string SoundWindowClose => ((ISoundKeysContainerUI)soundAdapter.SoundKeys).WindowClose;
        protected virtual void Awake()
        {
            _active = this.gameObject.activeSelf;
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
        [Inject]
        protected void Inject(IUISoundAdapter soundAdapter)
        {
            this.soundAdapter = soundAdapter;
        }

        public virtual void Initialize()
        {

        }
        public virtual UniTask InitializeAsync()
        {
            return UniTask.NextFrame();
        }

        /// <summary>
        /// Включение/выключение подокна
        /// </summary>
        public virtual void Switch()
        {
            SetActive(!IsActive);
        }

        /// <summary>
        /// Включение/выключение подокна
        /// </summary>
        /// <param name="value"></param>
        public virtual void SetActive(bool value)
        {
            SetActiveAsync(value).WrapErrors();
        }

        /// <summary>
        /// Включение/выключение подокна
        /// </summary>
        /// <param name="value"></param>
        public virtual async UniTask SetActiveAsync(bool value)
        {
            if (value)
            {
                if (_setActiveGameobject)
                    gameObject.SetActive(true);
                await AnimateOpenAsync();
            }
            else
            {
                await AnimateCloseAsync();
                if (_setActiveGameobject)
                    gameObject.SetActive(false);
            }
        }


        /// <summary>
        /// Анимация появления
        /// </summary>
        /// <returns></returns>
        protected async UniTask AnimateOpenAsync()
        {
            PlaySoundOpenWindow();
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
            PlaySoundCloseWindow();
            if (_animationComponents != null && _animationComponents.Length > 0)
            {
                await UniTask.WhenAll(_animationComponents.Select(x => x.CloseAsync()));
                foreach (var animationComponent in _animationComponents)
                {
                    animationComponent.Reset();
                }
            }
        }

        protected virtual void PlaySoundOpenWindow()
        {

            if (string.IsNullOrWhiteSpace(SoundWindowOpen)) return;

            soundAdapter.PlaySoundOther(SoundWindowOpen);
        }

        protected virtual void PlaySoundCloseWindow()
        {

            if (string.IsNullOrWhiteSpace(SoundWindowClose)) return;

            soundAdapter.PlaySoundOther(SoundWindowClose);
        }
    }
}
