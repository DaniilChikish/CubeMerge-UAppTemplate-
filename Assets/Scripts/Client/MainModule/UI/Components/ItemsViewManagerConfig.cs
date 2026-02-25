using System;
using System.Collections.Generic;

namespace UApp.Client.UI.Components
{
    using UnityEngine;

    /// <summary>
    /// Индивидуальные параметры для работы ResourceManager
    /// В этом классе прокидываем всякие настройки, которые нужны для настройки полета материальчиков
    /// </summary>
    public class ItemsViewManagerConfig : MonoBehaviour
    {
        /// <summary>
        /// Разброс материала при вылете
        /// </summary>
        public float scatter = 60f;
        
        /// <summary>
        /// Список с параметрами для материальчика, который
        /// вылетит когда игрок что то получит
        /// </summary>
        public List<MaterialRewardConfig> rewardConfig;
    }

    [Serializable]
    public class MaterialRewardConfig
    {
        /// <summary>
        /// Имя материала, к которому будет применена настройка смещения
        /// </summary>
        public string materialID;
        
        // Смещение точки спавна по X
        [Range(-1, 1)] public float minX;
        [Range(-1, 1)] public float maxX;
        
        // Смещение точки спавна по Y
        [Range(-1, 1)] public float minY;
        [Range(-1, 1)] public float maxY;
    }
}

