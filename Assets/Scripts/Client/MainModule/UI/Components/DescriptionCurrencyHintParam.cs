using UnityEngine;

namespace UApp.Client.UI.HUD.HintClouds.Params
{
    /// <summary>
    /// Параметры для Hint DescriptionCurrencyHintView
    /// </summary>
    public struct DescriptionCurrencyHintParam : IHintParam
    {
        public string Id;

        public Vector3 SpawnPosition;

        /// <summary>
        /// Текст, который будет находится на титулке
        /// </summary>
        public string TitleText;

        /// <summary>
        /// Описание материала
        /// </summary>
        public string DescriptionText;

        /// <summary>
        /// Количество материала на складе
        /// </summary>
        public int CountOnStock;

        public bool IsTutorialHint { get; set; }
    }
}

