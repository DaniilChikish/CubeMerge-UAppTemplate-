namespace UApp.Core.FuzzyLogic.Nodes
{        
    /// <summary>
    /// Застосовує трапецієдальну функцію до вхідного значення
    /// </summary>
    public class TrapezoidalFunctionNode : BaseINode
    {
        private TrapezoidalFuzzyTerm _term;

        public TrapezoidalFunctionNode(TrapezoidalFuzzyTerm term)
        {
            _term = term;
        }

        /// <summary>
        /// Застосовує трапецієдальну функцію до вхідного значення
        /// </summary>
        /// <returns></returns>
        public override Fuzzy Handle()
        {
            return _term.Evaluate(prevNode.Handle());
        }
    }
}
