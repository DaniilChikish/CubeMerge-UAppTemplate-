using UApp.Client.CoreMechanic;
using UnityEngine;

namespace UApp.Client.UI.Components
{
    /// <summary>
    /// Этот компонент вешается на гейм-обджект (картинка нашего реварда с количеством) на проекте Oregon
    /// </summary>
    public class RewardAgentComponent : BaseRewardAgentComponent
    {
        [SerializeField] private GameObject VFX_trail_xp;        // VFX для xp
        [SerializeField] private GameObject VFX_trail;           // VFX для всего остального

        public override void Init(string itemId, EntryType type, int count, IResourceTargetComponent target)
        {
            base.Init(itemId, type, count, target);

            InitializeVFX(target);
        }

        /// <summary>
        /// Инициализация VFX при старте полета
        /// </summary>
        public virtual void InitializeVFX( IResourceTargetComponent target )
        {
            VFX_trail_xp?.SetActive(false);
            VFX_trail?.SetActive(false);

            if (target.IsCanReceive("xp")) {
                VFX_trail_xp?.SetActive(true);
            }
            else {
                VFX_trail?.SetActive(true);
            }
        }
    }
}

