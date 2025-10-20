using System;

namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    public class HeapSort : SortingAlgorithm
    {
        public override string Name => "HeapSort";

        public override void Sort(int[] array)
        {
            if (array == null || array.Length <= 1) return;
            ResetStats();
            int n = array.Length;
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(array, n, i);

            for (int i = n - 1; i > 0; i--)
            {
                Swap(array, 0, i);
                Heapify(array, i, 0);
            }
        }

        private void Heapify(int[] arr, int n, int i)
        {
            int largest = i;
            int l = 2 * i + 1;
            int r = 2 * i + 2;

            if (l < n)
            {
                IncComp();
                if (arr[l] > arr[largest]) largest = l;
            }
            if (r < n)
            {
                IncComp();
                if (arr[r] > arr[largest]) largest = r;
            }
            if (largest != i)
            {
                Swap(arr, i, largest);
                Heapify(arr, n, largest);
            }
        }

        private void Swap(int[] arr, int i, int j)
        {
            if (i == j) return;
            IncSwap();
            int t = arr[i]; arr[i] = arr[j]; arr[j] = t;
        }
    }
}