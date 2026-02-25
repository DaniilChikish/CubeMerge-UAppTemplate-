namespace UApp.Core.FuzzyLogic.Nodes
{
    /// <summary>
    /// Відсікає значення що не проходять в рамки
    /// </summary>
    public class GateNode : BaseINode
    {
        private float _min;
        private float _max;

        public GateNode(float min, float max)
        {
            _min = min;
            _max = max;
        }

        /// <summary>
        /// Відсікає значення що не проходять в рамки
        /// </summary>
        /// <returns></returns>
        public override Fuzzy Handle()
        {
            var value = prevNode.Handle();
            if (value < _min || value > _max)
            {
                return new Fuzzy(0);
            }
            else 
                return value;
        }
    }
}
