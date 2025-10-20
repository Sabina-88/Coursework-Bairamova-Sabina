using System;
using System.Diagnostics;

namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    public class SortResult
    {
        public int[] SortedArray { get; set; }
        public long Comparisons { get; set; }
        public long Swaps { get; set; }
        public double ElapsedMilliseconds { get; set; }
        public string AlgorithmName { get; set; }
    }

    public class Experiment
    {
        /// <summary>
        /// Запускає один алгоритм на копії масиву, повертає результат.
        /// </summary>
        public SortResult RunSingle(SortingAlgorithm algo, int[] array)
        {
            int[] copy = new int[array.Length];
            Array.Copy(array, copy, array.Length);
            algo.ResetStats();

            var sw = Stopwatch.StartNew();
            algo.Sort(copy);
            sw.Stop();

            return new SortResult
            {
                SortedArray = copy,
                Comparisons = algo.Comparisons,
                Swaps = algo.Swaps,
                ElapsedMilliseconds = sw.Elapsed.TotalMilliseconds,
                AlgorithmName = algo.Name
            };
        }

        /// <summary>
        /// Порівняння усіх чотирьох алгоритмів на однакових вхідних даних.
        /// Виводить результати в консоль.
        /// </summary>
        public string CompareAll(int[] array)
        {
            var algorithms = new SortingAlgorithm[]
            {
                new QuickSort(),
                new HeapSort(),
                new SmoothSort(), // спрощений
                new IntroSort()
            };

            string resultText = "";

            foreach (var alg in algorithms)
            {
                var r = RunSingle(alg, array);
                resultText +=
                    $"--- {alg.Name} ---\r\n" +
                    $"Час: {r.ElapsedMilliseconds:F2} мс\r\n" +
                    $"Порівнянь: {r.Comparisons}\r\n" +
                    $"Перестановок: {r.Swaps}\r\n" +
                    $"Практична складність: {ComplexityHelper.Estimate(r.Comparisons, array.Length)}\r\n" +
                    $"Відсортовано правильно: {(ResultChecker.IsSorted(r.SortedArray) ? "Так" : "Ні")}\r\n\r\n";
            }
            
            return resultText;
        }
    }
 }