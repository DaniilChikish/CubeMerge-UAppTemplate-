using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UApp.Core.FuzzyLogic
{
    public static class FuzzyOperations
    {
        // Метод для виконання заперечення
        public static Fuzzy NOT(this Fuzzy fuzzy)
        {
            // Приклад: заперечення значення
            return new Fuzzy(1 - fuzzy.Value);
        }

        public static Fuzzy AND(this Fuzzy a, Fuzzy b)
        {
            return a & b;
        }
        public static Fuzzy OR(this Fuzzy a, Fuzzy b)
        {
            return a | b;
        }

        public static Fuzzy AggregateOR(params Fuzzy[] arguments)
        {
            // Приклад: вибір більшого значення
            return arguments.Max();
        }
        public static Fuzzy AggregateAND(params Fuzzy[] arguments)
        {
            // Приклад: вибір більшого значення
            return arguments.Min();
        }
        public static Fuzzy AggregateOR(IEnumerable<Fuzzy> arguments)
        {
            // Приклад: вибір більшого значення
            return arguments.Max();
        }
        public static Fuzzy AggregateAND(IEnumerable<Fuzzy> arguments)
        {
            // Приклад: вибір більшого значення
            return arguments.Min();
        }
    }
}