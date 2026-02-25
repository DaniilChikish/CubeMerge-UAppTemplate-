namespace UApp.Core.FuzzyLogic.Nodes
{
    internal class DevideNode : BaseMathfNode
    {
        public DevideNode(float min, float max) : base(min, max)
        {
        }

        public DevideNode(float min, float max, TrapezoidalFuzzyTerm term) : base(min, max, term)
        {
        }

        protected override Fuzzy Calculate(Fuzzy fuzzy, float argument)
        {
            return fuzzy / argument;
        }
    }
}
