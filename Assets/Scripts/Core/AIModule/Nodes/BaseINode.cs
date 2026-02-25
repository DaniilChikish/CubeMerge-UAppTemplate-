namespace UApp.Core.FuzzyLogic.Nodes
{
    public abstract class BaseINode : IFuzzyLogicNode
    {
        protected IFuzzyLogicNode prevNode;
        protected IFuzzyLogicNode nextNode;

        public void AddNext(IFuzzyLogicNode node)
        {
            nextNode = node;
        }
        public void AddPrev(IFuzzyLogicNode node)
        {
            prevNode = node;
            prevNode.AddNext(this);
        }
        public abstract Fuzzy Handle();
        public BaseINode Add(BaseINode node)
        {
            node.AddPrev(this);
            return node;
        }
    }
}
