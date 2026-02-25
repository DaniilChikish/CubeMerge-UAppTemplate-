using System;

namespace UApp.Core.FuzzyLogic.Sensors
{
    public class IntFuzzySensor : IFuzzySensor
    {
        private Func<int> _getter;
        private int _min;
        private int _max;

        public IntFuzzySensor(Func<int> getter, int min, int max)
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
