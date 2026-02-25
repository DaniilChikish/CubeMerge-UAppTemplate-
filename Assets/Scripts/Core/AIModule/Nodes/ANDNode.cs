using System.Linq;

namespace UApp.Core.FuzzyLogic.Nodes
{
    public class ANDNode : BaseVNode
    {
        public override Fuzzy Handle()
        {
            return FuzzyOperations.AggregateAND(prevNodes.Select(x => x.Handle()));
        }
    }
}
