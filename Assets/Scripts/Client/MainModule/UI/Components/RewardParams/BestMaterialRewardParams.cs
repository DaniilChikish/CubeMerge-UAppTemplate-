using UApp.Client.UI.Workers;

namespace UApp.Client.UI.Components
{
    public class BestMaterialRewardParams : MaterialRewardParams
    {
        public BestMaterialRewardParams() : base(RewardViewType.BestMaterial.ToString()) { }
        public BestMaterialRewardParams(RewardViewParams clone) : base(clone, RewardViewType.BestMaterial.ToString()) { }
    }
}
