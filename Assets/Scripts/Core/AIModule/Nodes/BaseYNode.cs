using System.Collections.Generic;
using Utility.Extensions;

namespace UApp.Core.FuzzyLogic.Nodes
{
    public abstract class BaseYNode : IFuzzyLogicNode
    {
        protected IFuzzyLogicNode leftNode;
        protected IFuzzyLogicNode rightNode;
        protected IFuzzyLogicNode nextNode;

        public void AddNext(IFuzzyLogicNode node)
        {
            nextNode = node;
        }
        public void AddLeftNode(IFuzzyLogicNode node)
        {
            leftNode = node;
            leftNode.AddNext(this);
        }
        public void AddRightNode(IFuzzyLogicNode node)
        {
            rightNode = node;
            rightNode.AddNext(this);
        }
        public abstract Fuzzy Handle();
    }
}