namespace UApp.Core.FuzzyLogic.Nodes
{
    /// <summary>
    /// Нормалізує вхід в заданих рамках
    /// </summary>
    public class ExtrudeNode : BaseINode
    {
        private float _min;
        private float _max;

        public ExtrudeNode(float min, float max)
        {
            _min = min;
            _max = max;
        }

        /// <summary>
        /// Нормалізує вхід в заданих рамках
        /// </summary>
        /// <returns>0 => _min; 1 => _max</returns>
        public override Fuzzy Handle()
        {
            var value = prevNode.Handle();
            return (value * (_max - _min)) + _min;
        }
    }
}
