namespace UApp.Core.FuzzyLogic.Invokers
{
    public class ConstantSensor : IFuzzySensor
    {
        private Fuzzy _value;

        public ConstantSensor(Fuzzy value)
        {
            _value = value;
        }

        public Fuzzy Read()
        {
            return _value;
        }
    }
}
