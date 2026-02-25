using System;

namespace UApp.Core.FuzzyLogic.Invokers
{
    public class FuzzyInvoker : IFuzzyInvoker
    {
        private TrapezoidalFuzzyTerm _term;
        private float _barier;
        private Action _action;

        public FuzzyInvoker(Action action, float barier = 0.5f, TrapezoidalFuzzyTerm term = null)
        {
            _term = term;
            _barier = barier;
            _action = action;
        }

        public bool Invoke(Fuzzy value)
        {
            if (_term == null)
            {
                if (value > _barier)
                {
                    _action.Invoke();
                    return true;
                }
            }
            else
            {
                if (_term.Evaluate(value) > _barier)
                {
                    _action.Invoke();
                    return true;
                }
            }
            return false;
        }
    }
}
