using System;

namespace UApp.Core.FuzzyLogic.Sensors
{
    public class FloatFuzzySensor : IFuzzySensor
    {
        private Func<float> _getter;
        private float _min;
        private float _max;

        public FloatFuzzySensor(Func<float> getter, float min, float max)
        {
            _getter = getter;
            _min = min;
            _max = max;
        }

        public Fuzzy Read()
        {
            return _getter.Invoke().Fuzzyficate(_min, _max);
        }
    }
}
