using System;

namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    public class QuickSort : SortingAlgorithm
    {
        public override string Name => "QuickSort";

        public override void Sort(int[] array)
        {
            if (array == null || array.Length <= 1) return;
            ResetStats();
            QuickSortRec(array, 0, array.Length - 1);
        }

        private void QuickSortRec(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int p = Partition(arr, low, high);
                QuickSortRec(arr, low, p - 1);
                QuickSortRec(arr, p + 1, high);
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

        private void Swap(int[] arr, int i, int j)
        {
            if (i == j) return;
            IncSwap();
            int t = arr[i]; arr[i] = arr[j]; arr[j] = t;
        }
    }
}