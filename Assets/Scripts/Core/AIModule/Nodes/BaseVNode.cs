using UApp.Core.FuzzyLogic;
using System.Collections.Generic;
using Utility.Extensions;

namespace UApp.Core.FuzzyLogic.Nodes
{
    public abstract class BaseVNode : IFuzzyLogicNode
    {
        protected List<IFuzzyLogicNode> prevNodes = new List<IFuzzyLogicNode>();
        protected IFuzzyLogicNode nextNode;
        public void AddPrev(IFuzzyLogicNode node)
        {
            if (!prevNodes.Contains(node))
            {
                prevNodes.Add(node);
                node.AddNext(this);
            }
        }
        public void AddPrev(IEnumerable<IFuzzyLogicNode> nodes)
        {
            nodes.ForEach(AddNext);
        }
        public void AddNext(IFuzzyLogicNode node)
        {
            nextNode = node;
        }

        public abstract Fuzzy Handle();
    }
}
