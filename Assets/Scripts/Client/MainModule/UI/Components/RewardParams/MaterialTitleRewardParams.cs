using UApp.Client.UI.Workers;

namespace UApp.Client.UI.Components
{
    /// <summary>
    /// Класс, который хранит в себе параметры того, как нужно начислить награду игроку
    /// </summary>
    public class MaterialTitleRewardParams : MaterialRewardParams
    {
        /// <summary>
        /// Ключ заголовку
        /// </summary>
        public string TitleKey;
        public MaterialTitleRewardParams(RewardViewParams clone) : base(clone, RewardViewType.TitleMaterial.ToString()) { }

        public MaterialTitleRewardParams(string titleKey) : base(RewardViewType.TitleMaterial.ToString())
        {
            TitleKey = titleKey;
        }
    }
}