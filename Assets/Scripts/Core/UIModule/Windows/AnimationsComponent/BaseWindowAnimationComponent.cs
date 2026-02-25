using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using System;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Компонент накидываем на контейнер окна или окно которое хотим анимировать при открытии или закрити окна
    /// Контейнер - это пустой обьект который растянуть на ввесь экран, pivot по центу и хранит в себе визуальные элементы окна
    /// На один контейнер можно добавлять больше одного компонента но для разных типов анимаций.
    /// Пример один для открытия окна второй для закрытия
    /// Достаточно просто накинуть компонент и выбрать тип анимации, окно само достанет компонент и будет вызывать методы анимации
    /// В метод <see cref="Reset"/> нужно сделать сброс всех действий что делали в анимации закрытия
    /// Для потдержки async await в DG.Tweening должен быть define UNITASK_DOTWEEN_SUPPORT
    /// </summary>
    public abstract class BaseWindowAnimationComponent : MonoBehaviour, IWindowAnimationComponent
    {
        [Header("Указать, какую аннимацию будем настраивать")]
        public AnimationType animate;

        [Header("Настроить кривые для анимации окна")]
        /// <summary>
        /// Применить ручную настройку анимации  
        /// </summary>
        [SerializeField] protected bool isManualAnimationCurve;
        
        /// <summary>
        /// Ручная настройка анимации открытия  
        /// </summary>
        [EnableIf("isManualAnimationCurve")]
        [SerializeField]
        private AnimationCurve _openCurve;
        protected AnimationCurve OpenAnimationCurve => isManualAnimationCurve ? _openCurve : DefaultOpenAnimationCurve;
        protected virtual AnimationCurve DefaultOpenAnimationCurve => new AnimationCurve(
            new Keyframe(0f, 0, 0f, 0f),
            new Keyframe(0.332f, 0.94315517f, 0.6970305f, 0.6970305f),
            new Keyframe(0.6295148f, 0.9889103f, -0.034956377f, -0.034956377f),
            new Keyframe(1.0041789f, 1f, 0.18423282f, 0.18423282f)
        );

        /// <summary>
        /// Ручная настройка анимации закрытия  
        /// </summary>
        [EnableIf("isManualAnimationCurve")]
        [SerializeField]
        private AnimationCurve _closeCurve;
        protected AnimationCurve CloseAnimationCurve => isManualAnimationCurve ? _closeCurve : DefaultCloseAnimationCurve;
        protected virtual AnimationCurve DefaultCloseAnimationCurve => new AnimationCurve(
            new Keyframe(0f, 0f, -1.1544099f, -1.1544099f),
            new Keyframe(0.5f, 1f, 0.7319877f, 0.7319877f)
        );

        [Header("Настроить паузу перед проигрыванием анимации окна")]
        /// <summary>
        /// Время пауза, которое мы ждем перед открытием окна.
        /// Нужно например, если окно поделено на разные слои (верхний, центральный и нижний), то, что
        /// бы они открывались с какой то задержкой
        /// </summary>
        [SerializeField] protected float waitTimeBeforeStart;
        
        [Header("Настроить скорость анимации")]
        /// <summary>
        /// Использовать уникальную скорость анимации?
        /// </summary>
        [SerializeField] protected bool isUseCustomSpeedAnimation = false;

       /// <summary>
        /// Скорость открытия окна
        /// </summary>
        protected float OpenDuration=> isUseCustomSpeedAnimation ? _customOpenDuration : DefaultOpenDuration;
        protected virtual float DefaultOpenDuration => .5f;
        
        [EnableIf("isUseCustomSpeedAnimation")]
        [SerializeField] private float _customOpenDuration;
        /// <summary>
        /// Скорость открытия/закрытия окна
        /// </summary>
        protected float CloseDuration => isUseCustomSpeedAnimation ? _customCloseDuration : DefaultCloseDuration;
        protected virtual float DefaultCloseDuration => .357f;
        [EnableIf("isUseCustomSpeedAnimation")]
        [SerializeField] private float _customCloseDuration;

        private CanvasGroup _canvasGroup;

        //добавляем на обьект который анимируем CanvasGroup для управление альфой в анимациях
        protected CanvasGroup CanvasGroup
        {
            get
            {
                if (_canvasGroup != null) return _canvasGroup;
                _canvasGroup = gameObject.GetComponent<CanvasGroup>();
                if (_canvasGroup == null)
                    _canvasGroup = gameObject.AddComponent<CanvasGroup>();

                return _canvasGroup;
            }
        }

        public async UniTask OpenAsync()
        {
            this.gameObject.SetActive(true);
            if (animate.HasFlag(AnimationType.Open))
                await AnimateOpenAsync();
        }

        public async UniTask CloseAsync(bool disable = false)
        {
            if (animate.HasFlag(AnimationType.Close))
                await AnimateCloseAsync(disable);
        }
        
        /// <summary>
        /// Проиграть анимацию открытия окна
        /// </summary>
        protected abstract UniTask AnimateOpenAsync();

        /// <summary>
        /// Проиграть анимацию закрытия окна
        /// </summary>
        protected abstract UniTask AnimateCloseAsync(bool disable);

        /// <summary>
        /// Сбрасываем состояние анимируемого обьекта после анимации закрытия
        /// </summary>
        public abstract void Reset();

        public virtual void ForcedOpen() => Reset();
        public abstract void ForcedClose();
    }

    [Flags]
    public enum AnimationType
    {
        Open = 1,
        Close = 2
    }
}