namespace UApp.Core.FuzzyLogic.Nodes
{
    public class MultiplicateNode : BaseMathfNode
    {
        public MultiplicateNode(float min, float max) : base(min, max)
        {
        }

        public MultiplicateNode(float min, float max, TrapezoidalFuzzyTerm term) : base(min, max, term)
        {
        }

        protected override Fuzzy Calculate(Fuzzy fuzzy, float argument)
        {
            return fuzzy * argument;
        }
    }
}
