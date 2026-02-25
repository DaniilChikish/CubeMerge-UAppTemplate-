using UApp.Client.Models.Public.Schemes;
using UApp.Core.DataModels.Public;

namespace UApp.Client.Models.Public
{
    /// <summary>
    /// Модель публичных данных рецептов награды сундуков
    /// </summary>
    public class RewardTemplatePublicModel : BasePublicModel<RewardTemplatePublicScheme>
    {
        public override string DataName => "rewardstemplates";

        public RewardTemplateItem Find(string schemeId) => Content.Find(x => x.Id == schemeId);
    }
}
