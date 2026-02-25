namespace UApp.Core.FuzzyLogic.Nodes
{
    public abstract class BaseMathfNode : BaseYNode
    {
        private TrapezoidalFuzzyTerm _term;
        private float _min;
        private float _max;

        public BaseMathfNode(float min, float max)
        {
            _min = min;
            _max = max;
        }
        public BaseMathfNode(float min, float max, TrapezoidalFuzzyTerm term) : this(min, max)
        {
            _term = term;
        }

        public override Fuzzy Handle()
        {
            if (_term == null)
            {
                return Calculate(leftNode.Handle(), rightNode.Handle().Defuzzyficate(_min, _max));
            }
            else
            {
                return Calculate(leftNode.Handle(), _term.Evaluate(rightNode.Handle()).Defuzzyficate(_min, _max));
            }
        }

        protected abstract Fuzzy Calculate(Fuzzy fuzzy, float argument);
    }
}
