namespace UApp.Core.FuzzyLogic.Nodes
{
    public class SensorNode : IFuzzyLogicNode
    {
        private IFuzzySensor _sensor;
        private IFuzzyLogicNode _nextNode;
        public SensorNode(IFuzzySensor sensor)
        {
            _sensor = sensor;
        }

        public void AddNext(IFuzzyLogicNode node)
        {
            _nextNode = node;
        }

        public Fuzzy Handle()
        {
            return _sensor.Read();
        }
        public BaseINode Add(BaseINode node)
        {
            node.AddPrev(this);
            return node;
        }
    }
}
