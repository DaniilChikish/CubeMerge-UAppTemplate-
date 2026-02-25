using UApp.Core.DataModels.Public;

namespace UApp.Client.Controllers.Triggers.CSA
{
    /// <summary>
    /// Публичная модель инстансов блоков комплексоного анализа
    /// Содержит параметры каждого инстанса блока
    /// </summary>
    public class ComplexAnalysisPublicModel : BasePublicModel<ComplexAnalysisPublicScheme>
    {
        public override string DataName => "csanalysis"; 
        public override bool ContainsInBuild => false;
        public override bool ContainsInCMS => false;
    }
}
