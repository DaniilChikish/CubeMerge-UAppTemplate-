namespace UApp.Core.FuzzyLogic.Nodes
{
    public class InvokerNode : BaseINode
    {
        private IFuzzyInvoker _invoker;

        public InvokerNode(IFuzzyInvoker invoker)
        {
            _invoker = invoker;
        }
        public override Fuzzy Handle()
        {
            var value = prevNode.Handle();

            _invoker.Invoke(value);

            return value;
        }
    }
}
