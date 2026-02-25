using DG.Tweening;
using System;
using TMPro;
using UApp.Client.CoreMechanic;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Services.Assets;
using UnityEngine;
using UnityEngine.UI;
using Utility.Extensions;
using Zenject;

namespace UApp.Client.UI.Components
{
    /// <summary>
    /// Этот компонент вешается на гейм-обджект (картинка нашего реварда с количеством).
    /// Выполняет логику полета в соответствующий таргет (см. <see cref="IResourceTargetComponent"/>).
    /// Летим в 3 фазы. Первая фаза - выпрыгивание на канвас.
    /// Вторая фаза - основной полет в цель.
    /// Третяя фаза - по прилету в цель скейлимся и фейдимся в 0.
    /// </summary>
    public class BaseRewardAgentComponent : MonoBehaviour, IRewardAgentComponent
    {
        [SerializeField] private TextMeshProUGUI _countText; 
        [SerializeField] private Image _image;
        
        [Tooltip("Скейл материальчика, на старте. Именно при создании")]
        [SerializeField, Range(0.0f, 2.0f)] private float _startScale = .5f;
        [Tooltip("Скейл материальчика, при появлении")]
        [SerializeField, Range(0.0f, 2.0f)] private float _startFlyScale = .5f;
        [Tooltip("Скейл материальчика, когда он долетает в таргет")]
        [SerializeField, Range(0.0f, 2.0f)] private float _finishFlyScale = .5f;
        
        
        [Tooltip("Максимальное время, за которое награда долетит до цели")]
        [SerializeField, Range(0.0f, 5.0f)] private float _maxFlyTime = 2.0f;
        [Tooltip("Минимальное время, за которое награда долетит до цели")]
        [SerializeField, Range(0.0f, 5.0f)] private float _minFlyTime = 1.0f;

        [Tooltip("Максимальное смещение в сторону при стартовом вылете в процентах относительно конца пути. " +
            "1 - сразу прыгнет в цель. " +
            "0 - остнется на точке вылета и потом полетит" +
            "0.15 - выпадет бытро на 15% от общего пути до цели, дальше полетит как всегда")]
        [SerializeField, Range(0.0f, 1.0f)] private float _maxXOffset = 0.15f;
        [Tooltip("Минимальное смещение в сторону при стартовом вылете в процентах относительно конца пути. " +
            "1 - сразу прыгнет в цель. " +
            "0 - остнется на точке вылета и потом полетит" +
            "0.15 - выпадет бытро на 15% от общего пути до цели, дальше полетит как всегда")]
        [SerializeField, Range(0.0f, 1.0f)] private float _minXOffset = 0.15f;

        [Tooltip("Множитель основного времени для стартового \"прыжка\" награды до основного полетя." +
            "Этот множитель умножается на общее время полета и получаем время стартового \"прыжка\".")]
        [SerializeField, Range(0.0f, 2.0f)] private float _startTimeMultiplier = 0.4f;
        [Tooltip("Множитель конечной фазы, когда награда уже долетела до цели." +
            "За это время награда заскейлится в 0 и зафейдится в 0.")]
        [SerializeField, Range(0.0f, 2.0f)] private float _endTimeMultiplier = 0.2f;

        [Tooltip("Тип сглаживания начальной фазы полета.")]
        [SerializeField] private Ease BeginEaseType;

        [Tooltip("Тип сглаживания основного полета.")]
        [SerializeField] private Ease MainFlyEaseType;

        [Tooltip("Тип сглаживания начальной фазы полета.")]
        [SerializeField] private Ease EndEaseType;

        [Header("Параметры анимации, как будет лететь материальчик в таргет")]
        [SerializeField] private float A_Deg = 135f;
        [SerializeField] private float A_Length = 0.35f;
        [SerializeField] private float B_Deg = 155f;
        [SerializeField] private float B_Length = 0.8f;
        
        /// <summary>
        /// Сохраняем колбек на время полета.
        /// 
        /// </summary>
        private Action _onArrivedCallback = null;
        private float _flyTime 
        {
            get
            {
                return UnityEngine.Random.Range(_minFlyTime, _maxFlyTime);
            }
        }

        private float _xOffset
        {
            get
            {
                return UnityEngine.Random.Range(_maxXOffset, _minXOffset);
            }
        }

        public string MaterialId { get; private set; }
        
        [Inject] private ISpriteAtlasProvider _spriteAtlasManager;
        [Inject] private IPublicModelProvider _publicModelProvider;

        private void SetImage(Sprite imageSprite)
        {
            _image.sprite = imageSprite;
        }

        /// <summary>
        /// Магия полета в нулевые координаты.
        /// По факту прилетаем в родителя, в котором были созданы.
        /// </summary>
        private void MakeTween()
        {
            Vector3 zeroPos = new Vector3(0, 0, transform.localPosition.z);
            
            Vector3 localForward = zeroPos - transform.localPosition;
            float beginTime = _flyTime * _startTimeMultiplier;
            float flyTime = _flyTime;
            float endTime = _flyTime * _endTimeMultiplier;
            float textFadeTime = flyTime / 2;

            Sequence sequence = DOTween.Sequence()
                .Append(transform
                    .DOLocalMove(transform.localPosition + localForward * _xOffset, beginTime)
                    .SetEase(BeginEaseType))
                .Join(_image.transform
                    .DOScale(_startFlyScale, beginTime)
                    .SetEase(BeginEaseType));

            if(_image != null)
            {
                sequence.Join(_image.DOFade(1, beginTime).SetEase(BeginEaseType));
            }

            sequence
                .Append(transform
                    .DOLocalPath(AnimationBezierPath(TrimZ(transform.localPosition), TrimZ(new Vector3(0, 0, transform.localPosition.z))), flyTime,
                        PathType.CubicBezier, PathMode.Ignore, 5, Color.cyan)
                    .SetSpeedBased().SetEase(MainFlyEaseType))

                .Join(_image.transform.DOScale(_finishFlyScale, flyTime).SetEase(EndEaseType))
                .Append(transform
                    .DOLocalMove(Vector3.zero, endTime)
                    .SetEase(MainFlyEaseType)
                    .OnStart(Arrived));

            if(_image != null)
            {
                sequence.Join(_image.DOFade(0, endTime).SetEase(EndEaseType));
                sequence.Join(_countText.DOFade(0, endTime).SetEase(EndEaseType));
            }
            sequence.OnComplete(OnFlyComplete);
            sequence.SetLink(gameObject);
        }

        private void OnFlyComplete()
        {
            // await UniTask.Delay(500);
            //DestroyObject();
        }

        private Vector3[] AnimationBezierPath(Vector3 start, Vector3 end)
        {
            Vector3 Vbase = end - start;
            Vector3 AV;
            Vector3 BV;
            if (end.x > start.x) {
                AV = ((Quaternion.AngleAxis(-A_Deg, Vector3.forward) * Vbase.normalized) * (Vbase.magnitude * A_Length));
                BV = ((Quaternion.AngleAxis(-B_Deg, Vector3.forward) * Vbase.normalized) * (Vbase.magnitude * B_Length));
            }
            else {
                AV = ((Quaternion.AngleAxis(A_Deg, Vector3.forward) * Vbase.normalized) * (Vbase.magnitude * A_Length));
                BV = ((Quaternion.AngleAxis(B_Deg, Vector3.forward) * Vbase.normalized) * (Vbase.magnitude * B_Length));
            }

            Vector3 A = AV + start;
            Vector3 B = BV + end;
            
            return new[] { end, A, B};
        }
        
        /// <summary>
        /// устанавливает значение по оси Z в 0 для корретной работы твинов по скорости
        /// </summary>
        /// <param name="value">вектор, который нужно корректировать</param>
        /// <returns>откорректированый вектор</returns>
        public Vector3 TrimZ(Vector3 value)
        {
            return new Vector3(value.x, value.y, 0) ;
        }
        
        public Vector3 TrimYZ(Vector3 value)
        {
            return new Vector3(value.x, 0, 0);
        }
        
        void DestroyObject()
        {
            Destroy(gameObject);
        }

        /// <summary>
        /// Дергается в конце твина.
        /// Возможен потенциальный баг, когда твин не закончится. Что-то куда-то не долетит.
        /// Объекты какие-то уже выключаться, а этот колбэк так и не вызовется.
        /// </summary>
        private void Arrived()
        {
            _onArrivedCallback?.Invoke();
        }

        public virtual void Init(string itemId, EntryType type, int count, IResourceTargetComponent target)
        {
            SetCountText(count);
            SetupMaterial(itemId, type);
        }

        public void SetCountText(int count)
        {
            _countText.text = count > 1 ? count.ConvertToCashForm() : "";
        }

        public void SetupMaterial(string entity, EntryType type)
        {
            MaterialId = entity;
            SetImage(GetSprite(entity, type));
        }

        private Sprite GetSprite(string entity, EntryType type)
        {
            switch (type)
            {
                case EntryType.Currency:
                    {
                        return _spriteAtlasManager.GetItemIcon(entity);
                    }
                case EntryType.Unit:
                    {
                        return _spriteAtlasManager.GetUnitIcon(entity);
                    }
                default:
                    {
                        return _spriteAtlasManager.GetSprite(entity, "ui_icons");
                    }
            }
        }

        public void Fly(Vector3 startPosition, Action callback)
        {
            _image.SetAlpha(0);
            _image.transform.localScale = new Vector3(_startScale, _startScale, _startScale);
            _onArrivedCallback = callback;
            transform.position = startPosition;
            gameObject.SetActive(true);
            MakeTween();
        }
    }
}
