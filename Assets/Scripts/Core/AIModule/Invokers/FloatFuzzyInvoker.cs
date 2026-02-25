using System;

namespace UApp.Core.FuzzyLogic.Invokers
{
    public class FloatFuzzyInvoker : IFuzzyInvoker
    {
        private TrapezoidalFuzzyTerm _term;
        private float _min;
        private float _max;
        private Action<float> _action;

        public FloatFuzzyInvoker(TrapezoidalFuzzyTerm term, float min, float max, Action<float> action)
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
