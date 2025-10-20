using System;

namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    /// <summary>
    /// Тут реалізовано СПРОЩЕНИЙ варіант "SmoothSort" як insertion sort.
    /// </summary>
    public class SmoothSort : SortingAlgorithm
    {
        public override string Name => "SmoothSort (спрощ.)";

        public override void Sort(int[] array)
        {
            if (array == null || array.Length <= 1) return;
            ResetStats();

            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;
                while (j >= 0)
                {
                    IncComp();
                    if (array[j] > key)
                    {
                        array[j + 1] = array[j];
                        IncSwap();
                        j--;
                    }
                    else break;
                }
                array[j + 1] = key;
            }
        }
    }
}