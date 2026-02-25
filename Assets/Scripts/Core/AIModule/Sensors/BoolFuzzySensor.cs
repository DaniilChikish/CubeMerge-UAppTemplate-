using System;

namespace UApp.Core.FuzzyLogic.Sensors
{
    public class BoolFuzzySensor : IFuzzySensor
    {
        private Func<bool> _getter;

        public BoolFuzzySensor(Func<bool> getter)
        {
            _getter = getter;
        }

        public Fuzzy Read()
        {
            return new Fuzzy(_getter.Invoke());
        }
    }
}
