using System.Linq;

namespace UApp.Core.FuzzyLogic.Nodes
{
    public class ORNode : BaseVNode
    {
        public override Fuzzy Handle()
        {
            return FuzzyOperations.AggregateOR(prevNodes.Select(x => x.Handle()));
        }
    }
}
