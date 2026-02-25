using UApp.Core.DataModels.Private.Schemes;
using System;
using System.Collections.Generic;

namespace UApp.Client.Controllers.Triggers.CSA
{
    public class ComplexAnalysisPrivateScheme : BasePrivateModelScheme
    {
        public Dictionary<int, ComplexAnalysisPrivateItem> Content = new Dictionary<int, ComplexAnalysisPrivateItem>();
        protected override Dictionary<string, object> SerializeProperties()
        {
            return new Dictionary<string, object>
            {
                ["Content"] = Content
            };
        }

        protected override void DeserializeProperties(Dictionary<string, object> data)
        {
            Content = GetValue<Dictionary<int, ComplexAnalysisPrivateItem>>("Content", data);
        }
    }
    [Serializable]
    public class ComplexAnalysisPrivateItem
    {
        public bool Activated;
        public bool PermanentlyDeactivated;
    }
}
