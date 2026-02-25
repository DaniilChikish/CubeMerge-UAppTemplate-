using UApp.Core.DataModels.Private;
using System.Collections.Generic;
using System.Linq;

namespace UApp.Client.Controllers.Triggers.CSA
{
    /// <summary>
    /// Модель данных блоков комплексного анализа.
    /// Хранит данные об инстансах блоков анализа
    /// </summary>
    public class ComplexAnalysisPrivateModel : BaseRuntimeModel<ComplexAnalysisPrivateScheme>
    {
        public override string DataName => "csanalysis";

        public void Activate(int id)
        {
            if (Data.Content.ContainsKey(id))
            {
                if (!Data.Content[id].PermanentlyDeactivated)
                    Data.Content[id].Activated = true;
            }
            else
            {
                Data.Content.Add(id, new ComplexAnalysisPrivateItem() { Activated = true });
            }
            Data.AddDirtyKey("Content");
        }
        public void Deactivate(int id, bool permanent)
        {
            Data.Content[id].Activated = false;
            Data.Content[id].PermanentlyDeactivated = permanent;
            Data.AddDirtyKey("Content");
        }

        internal IEnumerable<KeyValuePair<int, ComplexAnalysisPrivateItem>> ToList()
        {
            return Data.Content.ToList();
        }

        internal bool HasId(int id)
        {
            return Data.Content.ContainsKey(id);
        }
        internal bool CanActivate(int id)
        {
            return !HasId(id) || (!Data.Content[id].Activated && !Data.Content[id].PermanentlyDeactivated);
        }
        internal void Delete(int key)
        {
            Data.Content.Remove(key);
        }
    }
}
