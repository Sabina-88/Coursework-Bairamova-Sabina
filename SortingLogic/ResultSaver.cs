using System;
using System.IO;

namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    public static class ResultSaver
    {
        // параметр originalArray
        public static void SaveArrayToFile(string filename, int[] sortedArray, SortResult result = null, int[] originalArray = null)
        {
            using (var writer = new StreamWriter(filename))
            {
                writer.WriteLine("=".PadRight(70, '='));
                writer.WriteLine("РЕЗУЛЬТАТ УПОРЯДКУВАННЯ МАСИВУ");
                writer.WriteLine("=".PadRight(70, '='));
                writer.WriteLine($"Дата та час: {DateTime.Now}");
                writer.WriteLine($"Розмір масиву: {sortedArray.Length}");

                // Інформація про сортування
                if (result != null)
                {
                    writer.WriteLine();
                    writer.WriteLine("СТАТИСТИКА СОРТУВАННЯ:");
                    writer.WriteLine($"  Час виконання: {result.ElapsedMilliseconds:F2} мс");
                    writer.WriteLine($"  Кількість порівнянь: {result.Comparisons}");
                    writer.WriteLine($"  Кількість перестановок: {result.Swaps}");
                    writer.WriteLine($"  Практична складність: {ComplexityHelper.Estimate(result.Comparisons, sortedArray.Length)}");
                    writer.WriteLine($"  Використаний алгоритм: {result.AlgorithmName}");
                }

                // Початковий масив
                if (originalArray != null)
                {
                    writer.WriteLine();
                    writer.WriteLine("=".PadRight(70, '='));
                    writer.WriteLine("ПОЧАТКОВИЙ МАСИВ (ДО СОРТУВАННЯ):");
                    writer.WriteLine("=".PadRight(70, '='));
                    WriteArray(writer, originalArray, 100);
                }

                // Відсортований масив
                writer.WriteLine();
                writer.WriteLine("=".PadRight(70, '='));
                writer.WriteLine("ВІДСОРТОВАНИЙ МАСИВ (ПІСЛЯ СОРТУВАННЯ):");
                writer.WriteLine("=".PadRight(70, '='));
                WriteArray(writer, sortedArray, 100);

                // Якщо масив дуже великий, пишемо повідомлення
                if (sortedArray.Length > 100)
                {
                    writer.WriteLine();
                    writer.WriteLine($"[Показано перші 100 елементів з {sortedArray.Length}]");
                    writer.WriteLine("Щоб переглянути повний масив, скористайтесь кнопкою «Показати весь масив» у програмі.");
                    writer.WriteLine("Обмеження зроблено для зручності — великі масиви можуть займати багато місця у файлі.");
                }

                writer.WriteLine();
                writer.WriteLine("=".PadRight(70, '='));
                writer.WriteLine("КІНЕЦЬ ФАЙЛУ");
                writer.WriteLine("=".PadRight(70, '='));
            }
        }

        // Допоміжний метод для запису масиву
        private static void WriteArray(StreamWriter writer, int[] array, int maxElements)
        {
            int limit = Math.Min(array.Length, maxElements);

            for (int i = 0; i < limit; i++)
            {
                writer.Write($"{array[i],8}");

                if ((i + 1) % 10 == 0)
                {
                    writer.WriteLine();
                }
                else if (i < limit - 1)
                {
                    writer.Write(" ");
                }
            }

            // Якщо останній рядок не закінчився
            if (limit % 10 != 0)
            {
                writer.WriteLine();
            }
        }
    }
}