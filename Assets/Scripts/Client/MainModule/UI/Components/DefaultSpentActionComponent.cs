using DG.Tweening;
using UApp.Core.Services.Assets;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UApp.Client.UI.Components
{
    /// <summary>
    /// Этот компонент вешается на гейм-обджект (картинка нашего потраченого материала с количеством).
    /// Выполняет логику полета потраченого материала (см. <see cref="SpentActionComponent"/>).
    /// Летим в 2 фазы. Первая фаза - выпрыгивание на канвас.
    /// Вторая фаза - скейлимся и фейдимся в 0.
    /// </summary>
    public class DefaultSpentActionComponent : MonoBehaviour, ISpentActionComponent
    {
        [SerializeField] private TextMeshProUGUI _countText; 
        [SerializeField] private Image _image; 

        [Tooltip("Время, за которое материал пройдет _flyShowUpY смещение по Y")]
        [SerializeField] private float _moveShowTime = .5f;
        [Tooltip("Высота, на которую материал поднимется по Y вверх")]
        [SerializeField, Range(0.0f, 200f)] private float _flyShowUpY = 15f;
        [Tooltip("Время, за которое материал полностью проиграет альфу от 0 до 1")]
        [SerializeField] private float _visibleShowTime = 0.2f;
        [Tooltip("Время, за которое материал полностью проиграет скейл от 0 до 1")]
        [SerializeField] private float _scaleShowTime = 0.2f;
        
        
        [Tooltip("Время, за которое материал пройдет _moveHideTime смещение по Y")]
        [SerializeField] private float _moveHideTime = .7f;
        [Tooltip("Высота, на которую материал поднимется по Y вверх, после отображения")]
        [SerializeField, Range(0.0f, 200f)] private float _flyHideUpY = 30f;
        [Tooltip("Время, за которое материал полностью проиграет альфу от 1 до 0")]
        [SerializeField] private float _visibleHideTime = 0.4f;
        
        
        [Tooltip("Тип сглаживания начальной фазы полета.")]
        [SerializeField] private Ease BeginEaseType;

        [Tooltip("Тип сглаживания основного полета.")]
        [SerializeField] private Ease MainFlyEaseType;

        [Tooltip("Тип сглаживания начальной фазы полета.")]
        [SerializeField] private Ease EndEaseType;

        /// <summary>
        /// Сохраняем колбек на время полета.
        /// </summary>
        private Action _onArrivedCallback = null;
        private RectTransform _rectTransform;
       

        [Inject] private ISpriteAtlasProvider _spriteAtlasProvider;


        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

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
            Sequence sequence = DOTween.Sequence();
                
            // 1. Аннимация, когда мы отображаем игроку материал, который он потратил
            sequence.Append(_rectTransform
                    .DOLocalMove(_rectTransform.localPosition + new Vector3(0, _flyShowUpY, 0), _moveShowTime)
                    .SetEase(BeginEaseType))
                
                .Join(_rectTransform
                    .DOScale(1.0f, _scaleShowTime)
                    .SetEase(BeginEaseType));

            if (_image != null)
            {
                sequence.Join(_image.DOFade(1, _visibleShowTime).SetEase(BeginEaseType));
            }


            // 2. Аннимация, когда мы плавно хайдим игроку материал, который он потратил
            sequence.Append(_rectTransform
                .DOLocalMove(_rectTransform.localPosition + new Vector3(0, _flyHideUpY, 0), _moveHideTime)
                .SetEase(EndEaseType));

            if (_image != null)
            {
                sequence.Join(_image.DOFade(0, _visibleHideTime).SetEase(EndEaseType))
                    .Join(_countText.DOFade(0, _visibleHideTime)).SetEase(EndEaseType);
            }
  
                    
            sequence.OnComplete(DestroyObject);
            sequence.SetLink(gameObject);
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

        private void SetCountText(int count)
        {
            _countText.text = $"-{count}";
        }

        public void Init(string itemId, int count)
        {
            SetCountText(count);
            Sprite sprite = _spriteAtlasProvider.GetSprite(itemId, "items");
            SetImage(sprite);
        }

        public void Fly(Vector3 startPosition, Action callback)
        {
            _image.DOFade(0, 0);
            _rectTransform.localScale = new Vector3(0.5f, 0.5f, 0.0f);
            _onArrivedCallback = callback;
            _rectTransform.position = startPosition;
            gameObject.SetActive(true);
            MakeTween();
        }

    }
}
