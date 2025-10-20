using System;

namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    public class ArrayGenerator
    {
        private readonly Random rnd = new Random();

        public int[] GenerateRandom(int size, int min, int max)
        {
            int[] a = new int[size];
            for (int i = 0; i < size; i++)
                a[i] = rnd.Next(min, max + 1);
            return a;
        }

        public int[] GenerateSorted(int size, int min, int max)
        {
            int[] a = new int[size];
            if (size == 1) { a[0] = min; return a; }

            for (int i = 0; i < size; i++)
            {
                // Рівномірний розподіл у діапазоні (цілочисельне)
                a[i] = min + (int)((long)i * (max - min) / Math.Max(1, size - 1));
            }
            return a;
        }

        public int[] GenerateReverseSorted(int size, int min, int max)
        {
            var a = GenerateSorted(size, min, max);
            Array.Reverse(a);
            return a;
        }
    }
}