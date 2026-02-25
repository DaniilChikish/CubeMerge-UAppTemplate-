using System.Linq;

namespace UApp.Core.FuzzyLogic.Nodes
{
    public class AverageNode : BaseVNode
    {
        public override Fuzzy Handle()
        {
            return new Fuzzy(prevNodes.Average(x => x.Handle().Value));
        }
    }
}
