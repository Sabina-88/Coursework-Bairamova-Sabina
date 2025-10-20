using System;

namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    public class IntroSort : SortingAlgorithm
    {
        public override string Name => "IntroSort";

        public override void Sort(int[] array)
        {
            if (array == null || array.Length <= 1) return;
            ResetStats();
            int maxDepth = (int)(2 * Math.Floor(Math.Log(Math.Max(2, array.Length), 2)));
            IntroSortRec(array, 0, array.Length - 1, maxDepth);
        }

        private void IntroSortRec(int[] arr, int low, int high, int depthLimit)
        {
            int size = high - low + 1;
            if (size <= 16)
            {
                InsertionSort(arr, low, high);
            }
            else if (depthLimit == 0)
            {
                HeapSortPart(arr, low, high);
            }
            else
            {
                int p = Partition(arr, low, high);
                IntroSortRec(arr, low, p - 1, depthLimit - 1);
                IntroSortRec(arr, p + 1, high, depthLimit - 1);
            }
        }

        private int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                IncComp();
                if (arr[j] <= pivot)
                {
                    i++;
                    Swap(arr, i, j);
                }
            }
            Swap(arr, i + 1, high);
            return i + 1;
        }

        private void InsertionSort(int[] arr, int low, int high)
        {
            for (int i = low + 1; i <= high; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= low)
                {
                    IncComp();
                    if (arr[j] > key)
                    {
                        arr[j + 1] = arr[j];
                        IncSwap();
                        j--;
                    }
                    else break;
                }
                arr[j + 1] = key;
            }
        }

        // Сортування купою лише для підмасиву arr[low..high]
        private void HeapSortPart(int[] arr, int low, int high)
        {
            int length = high - low + 1;
            // Побудова купи "на місці" із використанням відображення індексів: вузол k -> елемент за індексом low + k
            for (int i = length / 2 - 1; i >= 0; i--)
                HeapifyPart(arr, length, i, low);

            for (int i = length - 1; i > 0; i--)
            {
                Swap(arr, low, low + i);
                HeapifyPart(arr, i, 0, low);
            }
        }

        private void HeapifyPart(int[] arr, int n, int i, int offset)
        {
            int largest = i;
            int l = 2 * i + 1;
            int r = 2 * i + 2;

            if (l < n)
            {
                IncComp();
                if (arr[offset + l] > arr[offset + largest]) largest = l;
            }
            if (r < n)
            {
                IncComp();
                if (arr[offset + r] > arr[offset + largest]) largest = r;
            }
            if (largest != i)
            {
                Swap(arr, offset + i, offset + largest);
                HeapifyPart(arr, n, largest, offset);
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