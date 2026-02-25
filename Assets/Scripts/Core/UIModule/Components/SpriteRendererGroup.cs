using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Временный прототип для настройки альфы всем SpriteRenderer дочерним объектам
    /// </summary>
    // Добавить Base класс и сделать логику для Spine
    public class SpriteRendererGroup : MonoBehaviour
    {
        enum GroupMode { Auto, Manual }

        [SerializeField] private GroupMode groupMode;

        [Space, Range(0f, 1f)]
        [SerializeField] private float alpha = 1f;

        [Space]
        [SerializeField] private List<SpriteRenderer> spriteRenderers;

        private void OnValidate()
        {
            if (groupMode == GroupMode.Auto)
            {
                FindSpriteRenderers();
            }

            SetAlphaGroup();
        }

        public void FindSpriteRenderers()
        {
            spriteRenderers = new List<SpriteRenderer>();

            foreach (var child in GetComponentsInChildren<SpriteRenderer>(true))
            {
                spriteRenderers.Add(child);
            }
        }

        private void SetAlphaGroup()
        {
            foreach (var sprite in spriteRenderers)
            {
                sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, alpha);
            }
        }

        public void SetAlphaGroup(float alpha)
        {
            this.alpha = Mathf.Clamp01(alpha);

            SetAlphaGroup();
        }

        /// <summary>
        /// Плавное появление
        /// </summary>
        /// <param name="step">Шаг увеличения альфа канала</param>
        /// <param name="delay">Пауза между шагом</param>
        /// <returns></returns>
        public async UniTask Show(float step = 0.01f, int delay = 10)
        {
            for (float f = 0; f < 1f; f += step)
            {
                SetAlphaGroup(f);
                await UniTask.Delay(delay);
            }
        }

        /// <summary>
        /// Плавное исчезновение
        /// </summary>
        /// <param name="step">Шаг уменьшения альфа канала</param>
        /// <param name="delay">Пауза между шагом</param>
        /// <returns></returns>
        public async UniTask Hide(float step = 0.01f, int delay = 10)
        {
            for (float f = 1f; f > 0f; f -= step)
            {
                SetAlphaGroup(f);
                await UniTask.Delay(delay);
            }
        }
    }
}
