using System.Collections.Generic;
using Utility.Extensions;

namespace UApp.Core.FuzzyLogic.Nodes
{
    public abstract class BaseANode : IFuzzyLogicNode
    {
        protected IFuzzyLogicNode prevNode;
        protected List<IFuzzyLogicNode> nextNodes = new List<IFuzzyLogicNode>();
        public void AddNext(IFuzzyLogicNode node)
        {
            if (!nextNodes.Contains(node))
            {
                nextNodes.Add(node);
            }
        }
        public void AddNext(IEnumerable<IFuzzyLogicNode> nodes)
        {
            nodes.ForEach(AddNext);
        }
        public void AddPrev(IFuzzyLogicNode node)
        {
            prevNode = node;
            prevNode.AddNext(prevNode);
        }

        public abstract Fuzzy Handle();
    }
}
