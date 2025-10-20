using System;

namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    public static class ComplexityHelper
    {
        public static string Estimate(long comparisons, int n)
        {
            if (n <= 1) return "1";
            double nlog = n * Math.Log(n);
            if (comparisons <= n) return "O(n)";
            if (comparisons <= nlog * 2) return "O(n log n)";
            if (comparisons <= (long)n * (long)n) return "O(n^2)";
            return "O(n^3) або більше";
        }
    }
}