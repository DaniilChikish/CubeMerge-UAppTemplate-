using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UApp.Core.FuzzyLogic.Rules
{
    public class RuleALL : List<KeyValuePair<IFuzzyLogicNode, IFuzzyInvoker>>, IFuzzyRule
    {
        public void Handle()
        {
            foreach (var rule in this)
            {
                rule.Value.Invoke(rule.Key.Handle());
            }
        }
    }
}
