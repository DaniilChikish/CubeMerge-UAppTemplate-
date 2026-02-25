using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Utility;
using UApp.Core.UI.HUD;
using UApp.Core.UI.Interfaces;
using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Behaviors;
using UApp.Core.UI.Windows.Components;
using NaughtyAttributes;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utility.Extensions;
using Zenject;
using System.Threading;

namespace UApp.Core.UI.Windows.Controllers
{
    /// <summary>
    /// Контроллер накидываем на префаб окна.
    /// Класс содержит базовую логику и состояние окна. Реализует интерфейс <see cref="IWindowController"/>
    /// Управляет анимацией открытия и закрытия. Для добавления анимации окна добавь компонент на окно либо на контенеры в этом окне <see cref="BaseWindowAnimationComponent"/>
    /// Контейнер - это пустой обьект который растянуть на ввесь экран, pivot по центу и хранит в себе визуальные элементы окна
    /// Управляет логикой клика мимо окна
    /// Контроллер может закрыть окно через метод <see cref="FireClose"/>
    /// Настройки окна которые приходят в <see cref="OpenWindowSignal"/> имеют высший приоритет чем настройки из префаба
    /// </summary>
    public abstract class BaseWindowController : MonoBehaviour, IWindowController
    {
        /// <summary>
        /// Параметры задаются в префабе окна
        /// </summary>
        [SerializeField] private bool releaseWindowAfterClose;

        /// <summary>
        /// Состояние HUDа при открытом окне
        /// </summary>
        [SerializeField] private HudState hudState;

        [SerializeField] protected Button[] closeButtons;

        [SerializeField] private WindowMissClickEffect _defaultMissClickEffect =
            WindowMissClickEffect.CloseWindow | WindowMissClickEffect.Block;

        [Tooltip("Окно будет без стандартного фейдера")] [SerializeField]
        private bool _disableDefaultFader;

        [SerializeField] private BaseWindowAnimationComponent[] _animationComponents;
        [SerializeField] private BaseGraphicLoader[] _staticBundledSprites;
        public bool DisableDefaultFader => _disableDefaultFader;

        public WindowMissClickEffect DefaultMissClickEffect => _defaultMissClickEffect;

        protected new Camera camera;
        protected WindowMissClickEffect _missClickEffect;
        protected BaseWindowParams _params;
        protected IGameManager gameManager;
        protected IUISoundAdapter soundAdapter;

        public WindowStatesEnum State { get; protected set; }
        public bool ReleaseWindowAfterClose => releaseWindowAfterClose;
        public HudState HudState => hudState;

        public BaseWindowAnimationComponent[] AnimationComponents => _animationComponents;

        private CanvasGroup _canvasGroup;

        private Image _clickImage;
        private IDisposable _missClickSubscription;

        /// <summary>
        /// Свойство ответственное за проигрывание звука при открытии окна
        /// </summary>
        protected virtual string SoundWindowOpen => ((ISoundKeysContainerUI)soundAdapter.SoundKeys).WindowOpen;

        /// <summary>
        /// Свойство ответственное за проигрывание звука при закрытии окна
        /// </summary>
        protected virtual string SoundWindowClose => ((ISoundKeysContainerUI)soundAdapter.SoundKeys).WindowClose;

        //добавляем на окно CanvasGroup для запрета кликать на окно во время анимации
        private CanvasGroup CanvasGroup
        {
            get
            {
                if (_canvasGroup != null) return _canvasGroup;
                _canvasGroup = GetComponent<CanvasGroup>();
                if (_canvasGroup == null)
                    _canvasGroup = gameObject.AddComponent<CanvasGroup>();

                return _canvasGroup;
            }
        }

        /// <summary>
        /// Чи можна прожати кнопку закрити вікно
        /// </summary>
        public bool CloseButtonInteractable => closeButtons != null &&
                                               closeButtons.Any(b => b.interactable && b.gameObject.activeInHierarchy);

        [Inject]
        protected void Inject(IBaseCamerasManager cameraManager, IGameManager gameManager, IUISoundAdapter soundAdapter)
        {
            this.gameManager = gameManager;
            this.soundAdapter = soundAdapter;
            camera = cameraManager.CurrentCamera;
        }

        protected virtual void Awake()
        {
            var clickObj = new GameObject("ClickObject");
            clickObj.AddComponent<RectTransform>();
            clickObj.transform.SetParent(transform);
            clickObj.transform.SetAsFirstSibling();
            ResetTransform(clickObj.transform);

            //image для поимки кликов
            _clickImage = clickObj.AddComponent<Image>();
            _clickImage.color = Color.clear;

            var closeArea = clickObj.AddComponent<Button>();
            closeArea.transition = Selectable.Transition.None;
            closeArea.onClick.AddListener(MissClick);

            if (closeButtons != null)
            {
                foreach (var closeButton in closeButtons)
                {
                    closeButton.onClick.AddListener(FireClose);
                }
            }
        }

        [Button]
        private void FindAllAnimatonComponents()
        {
            _animationComponents = GetComponentsInChildren<BaseWindowAnimationComponent>();
        }
        [Button]
        private void FindAllSpriteLoaders()
        {
            _staticBundledSprites = GetComponentsInChildren<BaseGraphicLoader>();
        }

        /// <summary>
        /// Получить вес, который нужен, что бы вытолкнуть окно из очереди
        ///
        /// Помимо всех настроек окна, иногда нужно более точечно открывать/закрывать окна
        /// Для этого нужно использовать переменную WeightDisplace (вес выталкивания окна)
        ///
        /// Например: если окно А имеет WeightDisplace = 1, а окно B имеет WeightDisplace = 2,
        /// то когда окно А скажет, закройтесь все окна и покажите меня, то окно B скажет,
        /// нет парень, у тебя вес меньше чем у меня, так что заткнись, и стань в очередь, и
        /// жди, пока я закроюсь.
        ///
        /// Пока текущая механика нужна в LevelManager. 
        /// </summary>
        public virtual float WeightDisplace => 1;

        /// <summary>
        /// Замена Awakе. Но в этом методе уже отработал Zenject в отличии от Awake
        /// </summary>
        public virtual void Initialize()
        {
        }
        protected virtual void MissClick() => MissClick(null);
        protected virtual void MissClick(UIMissClickSignal signal)
        {
            if (_missClickEffect.HasFlag(WindowMissClickEffect.CloseWindow))
                FireClose();
        }

        /// <summary>
        /// Процесс открытия окна
        /// </summary>
        /// <param name="customParams">Параметры которые передали окну</param>
        /// <param name="missClickBehaviour">Поведение окна при клике мимо него</param>
        /// <returns></returns>
        public async UniTask OpenAsync(BaseWindowParams customParams, WindowMissClickEffect? missClickBehaviour)
        {
            bool isNullOrDefaultEnum =
                missClickBehaviour == null || missClickBehaviour == default; //подумать что если мы захотим ему
            //принудительно передаать 0
            if (isNullOrDefaultEnum)
                _missClickEffect = _defaultMissClickEffect;
            else
                _missClickEffect = missClickBehaviour.Value;

            _clickImage.raycastTarget = _missClickEffect.HasFlag(WindowMissClickEffect.Block);
            HandleParams(customParams);

            State = WindowStatesEnum.Opening;
            CanvasGroup.interactable = false;
            await BeforeOpenHookAsync();
            gameObject.SetActive(true);
            BeforeOpenHook();
           _missClickSubscription = MessageBroker.Default.Receive<UIMissClickSignal>().Subscribe(MissClick);

            //await UniTask.WaitForEndOfFrame();
            await AnimateOpenAsync();

            //OpenCompleted();
        }

        protected virtual void HandleParams(BaseWindowParams customParams)
        {
            _params = customParams;
        }

        /// <summary>
        /// После инстантиирования окна приводим трансформ к эталону. (растянутое окно на ввесь экран)
        /// </summary>
        public void ResetTransform()
        {
            ResetTransform(transform);
        }

        protected void ResetTransform(Transform t)
        {
            t.localPosition = Vector3.zero;
            var rect = (RectTransform)t;
            rect.anchoredPosition = rect.anchorMin = rect.sizeDelta = new Vector2();
            rect.anchorMax = Vector2.one;
            t.localScale = Vector3.one;
        }

        /// <summary>
        /// Окно открылось (проигралась анимация открытия)
        /// </summary>
        public void CompleteOpen()
        {
            State = WindowStatesEnum.Opened;
            AfterOpenHook();
            CanvasGroup.interactable = true;
            MessageBroker.Default.Publish(new WindowOpenedSignal(gameObject.name));
        }

        /// <summary>
        /// Запросить закрытие окна (этот метод вешаем на кнопку закрытия)
        /// </summary>
        public virtual void FireClose()
        {
            MessageBroker.Default.Publish(new CloseWindowSignal(gameObject.name)
                { ReleaseWindowAfterClose = releaseWindowAfterClose });
        }

        /// <summary>
        /// Закрытие окна (вызывает поведение окна)
        /// isPlayCloseAnimation - проиграть анимацию закрытия окна?
        /// </summary>
        public async UniTask ProcessClose(bool isPlayCloseAnimation = true)
        {
            _missClickSubscription.Dispose();
            CanvasGroup.interactable = false;
            State = WindowStatesEnum.Closing;
            BeforeCloseHook();
            await BeforeCloseHookAsync();

            if (isPlayCloseAnimation)
            {
                await AnimateCloseAsync();
            }

            WindowClosed();
        }

        /// <summary>
        /// Окно закрылось (завершилась анимация закрытия)
        /// </summary>
        private void WindowClosed()
        {
            State = WindowStatesEnum.Closed;
            gameObject.SetActive(false);
            AfterCloseHook();
        }

        /// <summary>
        /// Метод используется для скрытия окна без его закрытия. Например, используеться в поведении окна <see cref="HideOtherWindowBehaviour"/>.
        /// </summary>
        public async UniTask HideAsync()
        {
            State = WindowStatesEnum.Hiding;
            BeforeHideHook();
            CanvasGroup.interactable = false;

            await AnimateCloseAsync();

            HideCompleted();
        }

        private void HideCompleted()
        {
            State = WindowStatesEnum.Hidden;
            gameObject.SetActive(false);
            AfterHideHook();
        }

        /// <summary>
        /// Показать окно если закрылось окно которое его спрятало
        /// </summary>
        public async UniTask ShowAsync()
        {
            State = WindowStatesEnum.Showing;
            gameObject.SetActive(true);
            BeforeShowHook();
            CanvasGroup.interactable = false;

            await AnimateOpenAsync();

            ShowCompleted();
        }

        private void ShowCompleted()
        {
            State = WindowStatesEnum.Opened;
            AfterShowHook();
            CanvasGroup.interactable = true;
        }

        #region Animation

        protected virtual async UniTask AnimateOpenAsync()
        {
            if (_animationComponents != null && _animationComponents.Length > 0)
            {
                PlaySoundOpenWindow();

                if (!_params.IsForciblyOpen)
                    await UniTask.WhenAll(_animationComponents.Select(x => x.OpenAsync()));
                else
                    _animationComponents.ForEach(x => x.ForcedOpen());
            }
        }

        protected virtual async UniTask AnimateCloseAsync()
        {
            if (_animationComponents != null && _animationComponents.Length > 0)
            {
                PlaySoundCloseWindow();

                if (!_params.IsForciblyClose)
                    await UniTask.WhenAll(_animationComponents.Select(x => x.CloseAsync()));
                else
                    _animationComponents.ForEach(x => x.ForcedClose());

                foreach (var animationComponent in _animationComponents)
                {
                    animationComponent.Reset();
                }
            }
        }

        protected virtual void PlaySoundOpenWindow()
        {

            if (string.IsNullOrWhiteSpace(SoundWindowOpen)) return;

            soundAdapter.PlaySoundWindow(SoundWindowOpen);
        }

        protected virtual void PlaySoundCloseWindow()
        {

            if (string.IsNullOrWhiteSpace(SoundWindowClose)) return;

            soundAdapter.PlaySoundWindow(SoundWindowClose);
        }

        #endregion

        #region Hook - необязательные методы, которые могут пригодится в дочерних классах

        /// <summary>
        /// Вызываем переда открытием окна
        /// Вызывается после BeforeOpenHookAsync
        /// </summary>
        /// <returns></returns>
        protected virtual void BeforeOpenHook()
        {
        }

        /// <summary>
        /// Вызываем переда открытием окна. Использовать для подготовки визуала окна + подгрузки ассетов для окна
        /// Вызывается перед BeforeOpenHook
        /// </summary>
        /// <returns></returns>
        protected virtual async UniTask BeforeOpenHookAsync()
        {
            await LoadBigSprites();
        }

        /// <summary>
        /// Окно открылось (проигралась анимация открытия)
        /// </summary>
        protected virtual void AfterOpenHook()
        {
        }

        /// <summary>
        /// Перед закрытием окна (перед началом анимации закрытия)
        /// </summary>
        protected virtual void BeforeCloseHook()
        {
        }

        /// <summary>
        /// Вызываем перед закрытием окна после BeforeCloseHook
        /// </summary>
        /// <returns></returns>
#pragma warning disable 1998
        protected virtual async UniTask BeforeCloseHookAsync()
#pragma warning restore 1998
        {
        }

        /// <summary>
        /// Окно закрылось (завершилась анимация закрытия)
        /// </summary>
        protected virtual void AfterCloseHook()
        {
            UnLoadBigSprites();
        }

        protected virtual void BeforeHideHook()
        {
        }

        protected virtual void AfterHideHook()
        {
        }

        protected virtual void BeforeShowHook()
        {
        }

        protected virtual void AfterShowHook()
        {
        }

        #endregion

        /// <summary>
        /// Загрузить все большие спрайты
        /// </summary>
        private async UniTask LoadBigSprites()
        {
            var tasks = new List<UniTask>();

            foreach (var loader in _staticBundledSprites)
            {
                if (loader)
                    tasks.Add(loader.LoadAsync());
            }

            await UniTask.WhenAll(tasks);
        }
        /// <summary>
        /// Выгрузить все большие спрайты
        /// </summary>
        private void UnLoadBigSprites()
        {
            foreach (var loader in _staticBundledSprites)
            {
                loader.Unload();
            }
        }
    }

    [Serializable]
    public class BaseWindowParams
    {
        public Type WindowBehaviourType;
        public WindowMissClickEffect? MissClickBehaviour;
        public HudState HudState;
        public int Weight;
        public Transform Parent;

        /// <summary>
        /// Вызывается после анимации закрытия
        /// </summary>
        public Action OnClose;

        public Action OnOpened;

        /// <summary>
        /// Без анимации открыть окно
        /// </summary>
        public bool IsForciblyOpen;

        /// <summary>
        /// Без анимации закрыть окно
        /// </summary>
        public bool IsForciblyClose;

        public Dictionary<string, object> SpecialOptions = new Dictionary<string, object>();

        public BaseWindowParams()
        {
        }

        public BaseWindowParams(Dictionary<string, object> specialOptions)
        {
            SpecialOptions = specialOptions;
        }

        /// <summary>
        /// Скопировать базовые параметры из другого инстанса
        /// </summary>
        /// <param name="baseWindowParams"></param>
        public virtual void CopyBaseParams(BaseWindowParams baseWindowParams)
        {
            WindowBehaviourType = baseWindowParams.WindowBehaviourType;
            MissClickBehaviour = baseWindowParams.MissClickBehaviour;
            HudState = baseWindowParams.HudState;
            Weight = baseWindowParams.Weight;
            SpecialOptions = baseWindowParams.SpecialOptions;
            Parent = baseWindowParams.Parent;
            OnClose = baseWindowParams.OnClose;
        }
    }

    public abstract class BaseWindowController<T> : BaseWindowController where T : BaseWindowParams
    {
        protected T CustomParams
        {
            get
            {
                if (_params is not T)
                {
                    Debug.Log("Type: " + _params.GetType());
                    Debug.Log("Expected: " + typeof(T));

                    var customParams = JObject.FromObject(_params.SpecialOptions).ToObject<T>();
                    customParams.CopyBaseParams(_params);
                    _params = customParams;
                }

                return _params as T;
            }
        }

        protected override void AfterCloseHook()
        {
            base.AfterCloseHook();
            CustomParams.OnClose?.Invoke();
        }

        protected override void AfterOpenHook()
        {
            base.AfterOpenHook();
            CustomParams.OnOpened?.Invoke();
        }

        public static WindowMissClickEffect? GetWindowMissClickEffectWithTutorial(bool isTutorial)
        {
            if (isTutorial)
                return WindowMissClickEffect.Block;
            else
                return null;
        }
    }

    [Flags]
    public enum WindowMissClickEffect
    {
        /// <summary>
        /// Блокируем клики что идут мимо окна
        /// </summary>
        Block = 1,

        /// <summary>
        /// Клик мимо окна закрывает его
        /// </summary>
        CloseWindow = 2
    }
}