using DG.Tweening;
using UApp.Client.CoreMechanic;
using UApp.Client.UI.Workers;
using UApp.Core.UI.HUD;
using UnityEngine;
using Zenject;

namespace UApp.Client.UI.Components
{
    /// <summary>
    /// Monobehaviour
    /// Вешается на элементы UI, которые являются целями (таргетами) для наград в игре.
    /// Особенности.
    /// Чтобы сделать таргет для наград в существующем UI нужно:
    /// 1. Определится будет ли RectTransform являющимся таргетом дергаться (punch) при прилете награды в него.
    ///     Если да, то необходимо создать доп. геймобджет по соседству с RectTransform, который будет дергаться.
    ///     Разместить pivot этого геймобджекта так, чтобы он совпадал с точкой, куда конкретно должна прилететь награда.
    /// 2. Если наш таргет по прилету не дергается (punch) то вешаем IResourceTargetComponent прямо на объект, в который надо лететь.
    ///     Если дергается то вешаем на объект, созданный в пункте 1.
    /// 3. Заполняем ссылки и параметры IResourceTargetComponent.
    /// 
    /// Таргет способен принимать все или конкретные айтемы.
    /// Если нам нужно, чтобы тагргет принимал конкретный айтем, то мы вносим айдишники в <see cref="_acceptedItemsIds"/>
    /// Если в <see cref="_acceptedItemsIds"/> пусто, дальше проверяется <see cref="_acceptedItemsTypes"/>. Это типы айтемов в админке.
    /// Если в типах пусто, то принимает все типы айтемов. 
    /// 
    /// Исключения работают, также но не принимают, а исключают конкретные айтемы или же целые типы. <see cref="_excludedItemsIds"/> <see cref="_excludedItemsTypes"/>
    /// На кнопке склада висит универсальный приемщик, все что не попало ни под какой фильтр поитогу полетит туда.
    /// </summary>
    public abstract class BaseResourceTargetComponent : MonoBehaviour, IResourceTargetComponent
    {
        protected IFlyRewardWorker _flyWorker;

        /// <summary>
        /// Указать класс, который весит на UI панели
        /// </summary>
        [SerializeField] private FadeHudGroup _fadeHudGroup;
        public FadeHudGroup FadeHudGroup => _fadeHudGroup;

        /// <summary>
        /// Нужно ли регистрировать таргет в ResourceManager
        /// </summary>
        [Tooltip("Нужно ли регистрировать таргет в ResourceManager")]
        [SerializeField] private bool _isNeedToRegisterTarget = true;

        /// <summary>
        /// Базовый префаб. Просто картинка, которая летит в таргет.
        /// </summary>
        [Tooltip("Базовый префаб. Просто картинка, которая летит в таргет.")]
        [SerializeField] private GameObject _defaultActionPrefab;

        /// <summary>
        /// VFX, который проигрывается на таргете в момент прилета награды.
        /// </summary>
        [Tooltip("VFX, который проигрывается на таргете в момент прилета награды.")]
        [SerializeField] private ParticleSystem _arrivedParticles;

        /// <summary>
        /// rect, который будет дергаться при прилете награды. Важно чобы у этого rect
        /// pivot был по середине (0.5, 0.5), тогда дерганье будет адекватным.
        /// </summary>
        [Tooltip("rect, который будет дергаться при прилете награды. Важно чобы у этого rect" +
            "pivot был по середине (0.5, 0.5), тогда дерганье будет адекватным.")]
        [SerializeField] private RectTransform _punchRect;

        [SerializeField] private RectTransform _targetRect;

        /// <summary>
        /// Амплитуда дерганья.
        /// </summary>
        [Tooltip("Амплитуда дерганья.")]
        [SerializeField] private Vector3 _arrivedScalePunch = new Vector3(0.11f, 0.11f, 0.0f);

        /// <summary>
        /// Время дерганья.
        /// </summary>
        [Tooltip("Время дерганья.")]
        [SerializeField] private float _arrivedScalePunchDuration = 0.2f;

        /// <summary>
        /// Сглаживание дерганья.
        /// </summary>
        [Tooltip("Сглаживание дерганья.")]
        [SerializeField] private Ease _arrivedScalePunchEase = Ease.OutSine;

        /// <summary>
        /// Наград постоянно прилетает много. Поэтому помним твин и перед созданием нового киляем его.
        /// </summary>
        private Tween _punchTween;

        public abstract bool IsUniversal { get; }

        public Transform TargetRect => _targetRect;

        [Inject]
        private void Inject(IFlyRewardWorker flyWorker)
        {
            _flyWorker = flyWorker;
        }

        protected virtual void OnEnable()
        {
            if (_targetRect == null)
                _targetRect = (RectTransform)this.transform;
            if (_isNeedToRegisterTarget)
            {
                _flyWorker.RegisterTarget(this, IsUniversal);
            }
        }

        void OnDisable()
        {
            if (_flyWorker == null)
                return;

            _flyWorker.RemoveTarget(this);
        }

        /// <summary>
        /// Выполняет дерганье. Важно помнить, что все награды летят как дети таргета, поэтому их тоже будет дергать.
        /// Чтобы этого избежать <see cref="IResourceTargetComponent"/> пункт 1.
        /// </summary>
        private void RewardArrivedAnimation()
        {
            if (_punchRect != null)
            {
                _punchTween?.Kill();
                _punchRect.localScale = Vector3.one;
                _punchTween = _punchRect
                    .DOPunchScale(_arrivedScalePunch, _arrivedScalePunchDuration)
                    .SetEase(_arrivedScalePunchEase);
            }
        }

        /// <summary>
        /// Чекает кастомные префабы.
        /// Если для этого таргета и этого айтема опредлен кастомный префаб, будет юзать его.
        /// Важно: На префабе обязан висеть <see cref="IRewardAgentComponent"/>
        /// </summary>
        /// <param name="itemId">Айдишник айтема, который выкидываем.</param>
        /// <returns>Префаб экшна, который полетит.</returns>
        public virtual GameObject GetPrefab(string itemId)
        {
            return _defaultActionPrefab;
        }

        /// <summary>
        /// Проверяет может ли таргет принять данный айтем?
        /// </summary>
        /// <param name="itemId">айдишник айтема, который выдается.</param>
        /// <returns>Может принять или нет.</returns>
        public abstract bool IsCanReceive(string itemId);
        public abstract bool IsCanReceive(string itemId, EntryType itemType);

        public void OnRewardArrive()
        {
            RewardArrivedAnimation();
        }

        public abstract void OnRewardStartFly(UnifiedStockableItemView cortege);
        public abstract void OnRewardArrive(UnifiedStockableItemView cortege);
    }
}