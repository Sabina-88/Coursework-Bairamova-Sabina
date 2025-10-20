using System;

namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    /// <summary>
    /// Базовий (абстрактний) клас для алгоритмів сортування.
    /// Він веде лічильники порівнянь і обмінів.
    /// </summary>
    public abstract class SortingAlgorithm
    {
        protected long comparisons = 0;
        protected long swaps = 0;

        public long Comparisons => comparisons;
        public long Swaps => swaps;

        public void ResetStats()
        {
            comparisons = 0; swaps = 0;
        }

        protected void IncComp() => comparisons++;
        protected void IncSwap() => swaps++;

        public abstract string Name { get; }
        public abstract void Sort(int[] array);
    }
}