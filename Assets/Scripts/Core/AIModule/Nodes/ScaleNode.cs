namespace UApp.Core.FuzzyLogic.Nodes
{
    public class ScaleNode : BaseYNode
    {
        public override Fuzzy Handle()
        {
            return leftNode.Handle() * rightNode.Handle().Value;
        }
    }
}
