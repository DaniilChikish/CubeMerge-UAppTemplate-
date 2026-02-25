using NaughtyAttributes;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.CommonElements
{
    /// <summary>
    /// Компонент для изменения материала на группе графических обьектов
    /// Например чтоб присвоить группе текстур черно-белый шейдер.
    /// </summary>
    public class GraphicsMaterialSwitcher : MonoBehaviour
    {
        /// <summary>
        /// Список обьектов к которым применяется материал
        /// </summary>
        [SerializeField] private List<Graphic> _graphicsList;

        /// <summary>
        /// Список материалов
        /// </summary>
        [SerializeField] private List<Material> _materials;

        /// <summary>
        /// Применять ли цвет материала к текстовым мешам при изменениии материала(сам шейдер к текстовым мешам не применяется)
        /// </summary>
        [SerializeField] private bool _setMaterialTintForText;

        public List<Material> Materials => _materials;
        /// <summary>
        /// Установить обьектам материал по индексу
        /// </summary>
        /// <param name="index"></param>
        public Material SetMaterial(int index)
        {
            var mat = _materials[index];
            foreach (var item in _graphicsList)
            {
                if (item is TextMeshProUGUI)
                    item.color = mat.color;
                else
                    item.material = mat;
            }
            return mat;
        }


        /// <summary>
        /// Установить обьектам материал по умолчанию
        /// </summary>
        [Button]
        public void SetDefaultMaterial()
        {
            foreach (var item in _graphicsList)
            {
                if (item is TextMeshProUGUI)
                    item.color = Color.white;
                else
                    item.material = null;
            }
        }

        /// <summary>
        /// Установить обьектам первый материал в списке
        /// </summary>
        [Button]
        public void SetMaterial()
        {
            SetMaterial(0);
        }

        /// <summary>
        /// Установить обьектам материал Кастомный или Дэфолтный
        /// </summary>
        public void SetMaterial(bool isDefaullt)
        {
            if (isDefaullt)
                SetDefaultMaterial();
            else
                SetMaterial();
        }

#if UNITY_EDITOR
        /// <summary>
        /// Найти все графические компоненты в потомках (только для редактора)
        /// </summary>
        [Button]
        private void FindAllGraphics()
        {
            _graphicsList = new List<Graphic>(this.gameObject.GetComponentsInChildren<Graphic>());
        }
#endif
    }
}
