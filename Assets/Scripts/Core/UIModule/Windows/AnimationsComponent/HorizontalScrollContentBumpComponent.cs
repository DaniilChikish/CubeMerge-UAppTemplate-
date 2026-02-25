using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Компонент для горизонтального списка, после формирования списка слегка бампит контент по горизонтали соотв. заданным параметрам
    /// </summary>
    [RequireComponent(typeof(HorizontalLayoutGroup))]
    public class HorizontalScrollContentBumpComponent : MonoBehaviour
    {
        [SerializeField] private float _offsetAfterCreateContentX = 15; // Смещение контента после создания
        [SerializeField] private float _offsetAfterCreateContentTime = 0.1f; // Время, за которое смещение контента после создания
        [SerializeField] private float _beginSpacing = 19;
        [SerializeField] private float _endSpacing = 17;
        
        /// <summary>
        /// Аннимация бампа контента
        /// </summary>
        private Tweener _tweener;

        private HorizontalLayoutGroup _contentHorizontalLayoutGroup;

        private void Awake()
        {
            _contentHorizontalLayoutGroup = GetComponent<HorizontalLayoutGroup>();
        }

        /// <summary>
        /// Проиграть аннимацию бампа контента
        /// </summary>
        public void Bump(Action onComplete = null)
        {
            // 1. При создании контента, мы ввесь контейнер немного смещаем вправо
            var pos = transform.localPosition;
            transform.localPosition = new Vector3(pos.x + Screen.width / _offsetAfterCreateContentX, pos.y, pos.z);


            // 2. Создать твин, который будет плавно менять Spacing контента
            _tweener?.Kill();
            _tweener = DOVirtual.Float(_beginSpacing, _endSpacing, _offsetAfterCreateContentTime, value =>
            {
                _contentHorizontalLayoutGroup.spacing = value;
            })
                .OnComplete(() => onComplete?.Invoke());
        }
    }
}