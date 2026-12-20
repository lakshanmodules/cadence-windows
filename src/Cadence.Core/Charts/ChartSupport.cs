using System;
using System.Collections.Generic;
using System.Linq;

namespace Cadence.Core.Charts
{
    /// <summary>
    /// Chart support: shared utilities for chart rendering and data transformation.
    /// </summary>
    public static class ChartSupport
    {
        /// <summary>
        /// Normalize values to 0-100 range.
        /// </summary>
        public static List<double> Normalize(List<double> values)
        {
            if (values.Count == 0)
                return new List<double>();

            var min = values.Min();
            var max = values.Max();
            var range = max - min;

            if (range == 0)
                return values.Select(_ => 50.0).ToList();

            return values.Select(v => (v - min) / range * 100).ToList();
        }

        /// <summary>
        /// Calculate moving average.
        /// </summary>
        public static List<double> MovingAverage(List<double> values, int window)
        {
            if (values.Count == 0 || window <= 0)
                return new List<double>();

            var result = new List<double>();
            for (int i = 0; i < values.Count; i++)
            {
                var start = Math.Max(0, i - window + 1);
                var windowValues = values.Skip(start).Take(i - start + 1).ToList();
                result.Add(windowValues.Average());
            }

            return result;
        }

        /// <summary>
        /// Calculate trend (positive, negative, or stable).
        /// </summary>
        public static TrendDirection CalculateTrend(List<double> values)
        {
            if (values.Count < 2)
                return TrendDirection.Stable;

            var first = values.First();
            var last = values.Last();
            var threshold = Math.Abs(first) * 0.1; // 10% threshold

            if (Math.Abs(last - first) < threshold)
                return TrendDirection.Stable;

            return last > first ? TrendDirection.Up : TrendDirection.Down;
        }

        /// <summary>
        /// Group values by category and sum.
        /// </summary>
        public static Dictionary<string, double> GroupAndSum<T>(IEnumerable<T> items, Func<T, string> keySelector, Func<T, double> valueSelector)
        {
            return items
                .GroupBy(keySelector)
                .ToDictionary(g => g.Key, g => g.Sum(valueSelector));
        }

        /// <summary>
        /// Get top N categories by value.
        /// </summary>
        public static List<KeyValuePair<string, double>> TopN(Dictionary<string, double> data, int n)
        {
            return data
                .OrderByDescending(kvp => kvp.Value)
                .Take(n)
                .ToList();
        }

        /// <summary>
        /// Calculate percentage change between two values.
        /// </summary>
        public static double PercentChange(double old, double current)
        {
            if (old == 0)
                return current > 0 ? 100 : 0;

            return (current - old) / Math.Abs(old) * 100;
        }
    }

    public enum TrendDirection
    {
        Up,
        Down,
        Stable
    }
}