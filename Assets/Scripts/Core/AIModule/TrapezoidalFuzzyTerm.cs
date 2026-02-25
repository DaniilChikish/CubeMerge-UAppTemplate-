using Newtonsoft.Json;
using System;
using UnityEngine;

namespace UApp.Core.FuzzyLogic
{
    [Serializable]
    public class TrapezoidalFuzzyTerm
    {
        [SerializeField, JsonProperty] private float min;
        [SerializeField, JsonProperty] private float leftShoulderEnd;
        [SerializeField, JsonProperty] private float rightShoulderStart;
        [SerializeField, JsonProperty] private float max;

        [JsonIgnore] public float Min { get => min; set => min = value; }
        [JsonIgnore] public float LeftShoulderEnd { get => leftShoulderEnd; set => leftShoulderEnd = value; }
        [JsonIgnore] public float RightShoulderStart { get => rightShoulderStart; set => rightShoulderStart = value; }
        [JsonIgnore] public float Max { get => max; set => max = value; }

        public TrapezoidalFuzzyTerm(float min, float leftShoulderEnd, float rightShoulderStart, float max)
        {
            Min = Mathf.Clamp01(min);
            LeftShoulderEnd = Mathf.Clamp01(leftShoulderEnd);
            RightShoulderStart = Mathf.Clamp01(rightShoulderStart);
            Max = Mathf.Clamp01(max);
        }

        public float Evaluate(float value)
        {
            // Трапеція функція приналежності
            if (value <= Min || value > Max)
                return 0;
            else if (value >= LeftShoulderEnd && value <= RightShoulderStart)
                return 1;
            else if (value < LeftShoulderEnd)
                return (value - Min) / (LeftShoulderEnd - Min);
            else
                return (Max - value) / (Max - RightShoulderStart);
        }
        public Fuzzy Evaluate(Fuzzy value)
        {
            return new Fuzzy(Evaluate(value.Value));
        }

        public static TrapezoidalFuzzyTerm Triangle(float min, float peak, float max)
        {
            return new TrapezoidalFuzzyTerm(min, peak, peak, max);
        }
        public static TrapezoidalFuzzyTerm RightTriangle(float min, float max)
        {
            return new TrapezoidalFuzzyTerm(min, max, max, max);
        }
        public static TrapezoidalFuzzyTerm LeftTriangle(float min, float max)
        {
            return new TrapezoidalFuzzyTerm(min, min, min, max);
        }
        public static TrapezoidalFuzzyTerm Rectangle(float min, float max)
        {
            return new TrapezoidalFuzzyTerm(min, min, max, max);
        }
    }
}
