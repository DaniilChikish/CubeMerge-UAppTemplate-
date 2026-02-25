using System;

namespace UApp.Core.FuzzyLogic.Invokers
{
    public class IntFuzzyInvoker : IFuzzyInvoker
    {
        private TrapezoidalFuzzyTerm _term;
        private int _min;
        private int _max;
        private Action<int> _action;

        public IntFuzzyInvoker(TrapezoidalFuzzyTerm term, int min, int max, Action<int> action)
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
