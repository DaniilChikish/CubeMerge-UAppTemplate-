using System.Collections.Generic;
using System.Linq;

namespace UApp.Core.FuzzyLogic.Rules
{
    public class RuleMAX : List<KeyValuePair<IFuzzyLogicNode, IFuzzyInvoker>>, IFuzzyRule
    {
        public void Handle()
        {
            var results = this.Select(x => x.Key.Handle()).ToList();
            var buffer = new List<KeyValuePair<Fuzzy, IFuzzyInvoker>>();
            for (int i = 0; i < this.Count; i++)
            {
                buffer.Add(new KeyValuePair<Fuzzy, IFuzzyInvoker>(results[i], this[i].Value));
            }

            foreach (var item in buffer.OrderByDescending(x => x.Key))
            {
                if (item.Value.Invoke(item.Key))
                    return;
            }
        }
    }
}
