using UApp.Client.UI.Workers;

namespace UApp.Client.UI.Components
{
    public class FlyRewardViewParams : RewardViewParams
    {
        /// <summary>
        /// Префаб матеріалу, котрий буде відображати нагороду гравця, котру він отримав
        /// Цей префаб матеріалу буде летіти в таргет
        /// Якщо не вказати RewardAction, то за замовчуванням цей матеріал буде братися із таргету
        /// </summary>
        public IRewardAgentComponent CustomRewardAgent { get; private set; }
        public int DelayedStart { get; private set; } = 0;
        public IResourceTargetComponent CustomTarget { get; set; }
        public FlyRewardViewParams() : base(RewardViewType.FlyMaterial.ToString()) { }
        public FlyRewardViewParams(RewardViewParams clone) : base(clone, RewardViewType.FlyMaterial.ToString())
        {
        }
        public FlyRewardViewParams SetCustomAgent(BaseRewardAgentComponent rewardAgent)
        {
            CustomRewardAgent = rewardAgent;
            return this;
        }
        public FlyRewardViewParams SetDelayedStart(int miliseconds)
        {
            DelayedStart = miliseconds;
            return this;
        }
        public RewardViewParams SetCustomTarget(IResourceTargetComponent target)
        {
            CustomTarget = target;
            return this;
        }
    }
}
