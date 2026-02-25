using System;
using UnityEngine;

namespace UApp.Core.FuzzyLogic
{
    /// <summary>
    /// Нечіткий тип.
    /// Приймає значення від 0 до 1 (float)
    /// </summary>
    public class Fuzzy : IComparable<Fuzzy>
    {
        public float Value { get; private set; }

        public Fuzzy(float value) { 
            Value = Mathf.Clamp01(value);
        }
        public Fuzzy(int value)
        {
            Value = Mathf.Clamp01(value);
        }
        public Fuzzy(bool value)
        {
            Value = value ? 1 : 0;
        }

        /// <summary>
        /// Перевизначення оператора додавання
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>сума значень</returns>
        public static Fuzzy operator +(Fuzzy a, Fuzzy b)
        {
            return new Fuzzy(a.Value + b.Value);
        }

        /// <summary>
        /// Перевизначення оператора віднімання
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>різниця значень</returns>
        public static Fuzzy operator -(Fuzzy a, Fuzzy b)
        {
            return new Fuzzy(a.Value - b.Value);
        }

        /// <summary>
        /// Перевизначення оператора додавання
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>сума значень</returns>
        public static Fuzzy operator +(Fuzzy a, float b)
        {
            return new Fuzzy(a.Value + b);
        }

        /// <summary>
        /// Перевизначення оператора віднімання
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>різниця значень</returns>
        public static Fuzzy operator -(Fuzzy a, float b)
        {
            return new Fuzzy(a.Value - b);
        }

        /// <summary>
        /// Перевизначення оператора множення
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>добуток значень</returns>
        public static Fuzzy operator *(Fuzzy a, float b)
        {
            return new Fuzzy(a.Value * b);
        }

        /// <summary>
        /// Перевизначення оператора ділення
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>частка значень</returns>
        /// <exception cref="DivideByZeroException"></exception>
        public static Fuzzy operator /(Fuzzy a, float b)
        {
            // Перевірка на ділення на нуль, щоб уникнути помилок
            if (b == 0)
            {
                throw new DivideByZeroException("Division by zero is not allowed.");
            }

            return new Fuzzy(a.Value / b);
        }

        /// <summary>
        /// Перевизначення оператора порівняння (==)
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>порівняння значень</returns>
        public static bool operator ==(Fuzzy a, Fuzzy b)
        {
            return a.Value == b.Value;
        }

        /// <summary>
        /// Перевизначення оператора порівняння (!=)
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>порівняння значень</returns>
        public static bool operator !=(Fuzzy a, Fuzzy b)
        {
            return a.Value != b.Value;
        }       
        
        /// <summary>
        /// Перевизначення оператора порівняння (>)
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>порівняння значень</returns>
        public static bool operator >(Fuzzy a, Fuzzy b)
        {
            return a.Value > b.Value;
        }

        /// <summary>
        /// Перевизначення оператора порівняння (<)
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>порівняння значень</returns>
        public static bool operator <(Fuzzy a, Fuzzy b)
        {
            return a.Value < b.Value;
        }

        /// <summary>
        /// Перевизначення оператора порівняння (>)
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>порівняння значень</returns>
        public static bool operator >(Fuzzy a, float b)
        {
            return a.Value > b;
        }

        /// <summary>
        /// Перевизначення оператора порівняння (<)
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>порівняння значень</returns>
        public static bool operator <(Fuzzy a, float b)
        {
            return a.Value < b;
        }

        /// <summary>
        /// Перевизначення оператора диз'юнкції (&)
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>мінімум</returns>
        public static Fuzzy operator &(Fuzzy a, Fuzzy b)
        {
            return new Fuzzy(Mathf.Min(a.Value, b.Value));
        }

        /// <summary>
        /// Перевизначення оператора кон'юнкції (|)
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>максимум</returns>
        public static Fuzzy operator |(Fuzzy a, Fuzzy b)
        {
            return new Fuzzy(Mathf.Max(a.Value, b.Value));
        }

        /// <summary>
        /// Перевизначення фенкції еквівалентності через порівняння значень
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            return obj is Fuzzy fuzzy &&
                   Value == fuzzy.Value;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Value);
        }

        /// <summary>
        /// Перевизначення функції компоратора через порівняння значень
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int CompareTo(Fuzzy other)
        {
            return this.Value.CompareTo(other.Value);
        }

        public override string ToString()
        {
            return Value.ToString();
        }
    }

    /// <summary>
    /// Фазифікація - перетворення конкретних значень на нечіткі,
    /// базуючись на заданих діапазонах.
    /// Дефазифікація - перетворення нечіткої величини на конкретні значення,
    /// базуючись на заданих діапазонах.
    /// </summary>
    public static class Fuzzyficator
    {
        public static Fuzzy Fuzzyficate(this float value, float min, float max)
        {
            return new Fuzzy((value - min) / (max - min));
        }
        public static Fuzzy Fuzzyficate(this int value, int min, int max)
        {
            return new Fuzzy((float)(value - min) / (float)(max - min));
        }
        public static Fuzzy Fuzzyficate(this Vector3 value, Vector3 min, Vector3 max)
        {
            Vector3 vectorAC = value - min;
            Vector3 vectorAB = max - min;

            return new Fuzzy(Vector3.Dot(vectorAC, vectorAB) / Vector3.Dot(vectorAB, vectorAB));
        }

        public static float Defuzzyficate(this Fuzzy value, float min, float max)
        {
            return ((max - min) * value.Value) + min;
        }
        public static int Defuzzyficate(this Fuzzy value, int min, int max)
        {
            return Mathf.RoundToInt((max - min) * value.Value) + min;
        }

        public static Vector3 Defuzzyficate(this Fuzzy value, Vector3 min, Vector3 max)
        {
            return Vector3.Lerp(min, max, value.Value);
        }
    }
}
