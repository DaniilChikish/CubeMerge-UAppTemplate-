using System;
using UnityEngine;

namespace UApp.Core.FuzzyLogic.Sensors
{
    public class Vector3FuzzySensor : IFuzzySensor
    {
        private Func<Vector3> _getter;
        private Vector3 _min;
        private Vector3 _max;

        public Vector3FuzzySensor(Func<Vector3> getter, Vector3 min, Vector3 max)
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
