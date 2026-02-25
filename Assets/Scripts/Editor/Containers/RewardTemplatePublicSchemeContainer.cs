using UApp.Client.Models.Public.Schemes;
using UnityEngine;

namespace UApp.Editor.Containers
{
    [CreateAssetMenu(fileName = "rewardstemplates", menuName = "ScriptableObjects/Tables/RewardTemplatePublicSchemeContainer")]
    internal class RewardTemplatePublicSchemeContainer : PublicListSchemeParseContainer<RewardTemplatePublicScheme, RewardTemplateItem>
    {
    }
}
