using System;
using System.Collections.Generic;

namespace UApp.Core.FuzzyLogic.Invokers
{
    public class SelectListItemInvoker<TItem> : IFuzzyInvoker
    {
        private TrapezoidalFuzzyTerm _term;
        private IReadOnlyList<TItem> _items;
        private int _min;
        private int _max;
        private Action<TItem> _action;

        public SelectListItemInvoker(IReadOnlyList<TItem> items, Action<TItem> action)
        {
            _items = items;
            _min = 0;
            _max = items.Count - 1;
            _term = TrapezoidalFuzzyTerm.RightTriangle(_min, _max);
            _action = action;
        }

        public bool Invoke(Fuzzy value)
        {
            _action.Invoke(_items[_term.Evaluate(value).Defuzzyficate(_min, _max)]);
            return true;
        }
    }
}
