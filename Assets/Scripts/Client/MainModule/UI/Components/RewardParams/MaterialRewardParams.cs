using UApp.Client.UI.Workers;
using System;

namespace UApp.Client.UI.Components
{
    /// <summary>
    /// Класс, который хранит в себе параметры того, как нужно начислить награду игроку
    /// </summary>
    public class MaterialRewardParams : RewardViewParams
    {
        public Action OnClick;

        /// <summary>
        /// Скейл материальчика, при появлении
        /// </summary>
        public float StartFlyScale;

        /// <summary>
        /// Параметр отвечает за автоматическое получение награды после анимации
        /// </summary>
        public bool AutoGetReward;
        public MaterialRewardParams() : base(RewardViewType.Material.ToString()) { }
        public MaterialRewardParams(RewardViewParams clone) : base(clone, RewardViewType.Material.ToString()) { }
        protected MaterialRewardParams(RewardViewParams clone, string inheritedtype) : base(clone, inheritedtype) { }
        protected MaterialRewardParams(string inheritedtype) : base(inheritedtype) { }
    }
}