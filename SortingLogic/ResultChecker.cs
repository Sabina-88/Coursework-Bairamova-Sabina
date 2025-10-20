namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    public static class ResultChecker
    {
        public static bool IsSorted(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
                if (arr[i] > arr[i + 1]) return false;
            return true;
        }
    }
}