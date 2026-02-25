using System;
using UnityEngine;

namespace UApp.Core.FuzzyLogic.Invokers
{
    public class VectorFuzzyInvoker : IFuzzyInvoker
    {
        private TrapezoidalFuzzyTerm _term;
        private Vector3 _min;
        private Vector3 _max;
        private Action<Vector3> _action;

        public VectorFuzzyInvoker(TrapezoidalFuzzyTerm term, Vector3 min, Vector3 max, Action<Vector3> action)
        {
            _term = term;
            _min = min;
            _max = max;
            _action = action;
        }

        public bool Invoke(Fuzzy value)
        {
            _action.Invoke(_term.Evaluate(value).Defuzzyficate(_min, _max));
            return true;
        }
    }
}
