using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Курсова_робота_ІП_43_Байрамова_Сабіна;

namespace Курсова_робота_ІП_43_Байрамова_Сабіна
{
    public partial class Form1 : Form
    {
        ArrayGenerator generator = new ArrayGenerator();
        Experiment experiment = new Experiment();

        int[] currentArray = null;
        int[] lastSortedArray = null;
        SortResult lastResult = null;

        bool cancelRequested = false; //  прапорець для зупинки анімації

        public Form1()
        {
            InitializeComponent();

            cmbGenType.SelectedIndex = 0;

            cmbAlgorithm.Items.AddRange(new string[]
            {
                "QuickSort",
                "HeapSort",
                "SmoothSort",
                "IntroSort"
            });
            cmbAlgorithm.SelectedIndex = 0;
        }

        // === Генерація масиву ===
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSize.Text, out int size) || size <= 0)
            {
                MessageBox.Show("Введіть правильний розмір масиву", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (size < 100 || size > 50000)
            {
                MessageBox.Show("Розмір масиву повинен бути в межах від 100 до 50000.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMin.Text, out int minValue) || !int.TryParse(txtMax.Text, out int maxValue))
            {
                MessageBox.Show("Введіть коректні межі для мінімального і максимального значення.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (minValue >= maxValue)
            {
                MessageBox.Show("Мінімум повинен бути меншим за максимум.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (minValue < -100000 || maxValue > 100000)
            {
                MessageBox.Show("Дозволені межі значень: від -100000 до 100000.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string type = cmbGenType.SelectedItem?.ToString() ?? "Випадковий";

            if (type == "Випадковий")
                currentArray = generator.GenerateRandom(size, minValue, maxValue);
            else if (type == "Впорядкований")
                currentArray = generator.GenerateSorted(size, minValue, maxValue);
            else if (type == "Зворотно впорядкований")
                currentArray = generator.GenerateReverseSorted(size, minValue, maxValue);
            lastSortedArray = null;
            lastResult = null;

            txtOutput.Text = $" Масив з {size} елементів згенеровано (у межах [{minValue}; {maxValue}]).\r\n";
        }

        // === Відсортувати ===
        private void btnSort_Click(object sender, EventArgs e)
        {
            if (currentArray == null)
            {
                MessageBox.Show("Спочатку згенеруйте масив", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selected = cmbAlgorithm.SelectedItem.ToString();
            SortingAlgorithm algo = selected switch
            {
                "QuickSort" => new QuickSort(),
                "HeapSort" => new HeapSort(),
                "SmoothSort" => new SmoothSort(),
                "IntroSort" => new IntroSort(),
                _ => new QuickSort()
            };

            var result = experiment.RunSingle(algo, currentArray);
            lastSortedArray = result.SortedArray;
            lastResult = result;

            txtOutput.Text =
                $" Алгоритм: {algo.Name}\r\n" +
                $"Час виконання: {result.ElapsedMilliseconds:F2} мс\r\n" +
                $"Порівнянь: {result.Comparisons}\r\n" +
                $"Перестановок: {result.Swaps}\r\n" +
                $"Практична складність: {ComplexityHelper.Estimate(result.Comparisons, currentArray.Length)}\r\n";
        }

        // === Показати масив ===
        private void btnShow_Click(object sender, EventArgs e)
        {
            if (currentArray == null)
            {
                MessageBox.Show("Масив ще не створено", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string show = "Початковий масив (перші 20 елементів):\r\n";
            show += string.Join(" ", currentArray.Take(20)) + (currentArray.Length > 20 ? " ..." : "");

            if (lastSortedArray != null)
            {
                show += "\r\n\r\nВідсортований масив (перші 20 елементів):\r\n";
                show += string.Join(" ", lastSortedArray.Take(20)) + (lastSortedArray.Length > 20 ? " ..." : "");
            }

            txtOutput.Text = show;
        }

        // === Зберегти у файл ===
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lastSortedArray == null)
            {
                MessageBox.Show("Немає відсортованого масиву для збереження", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text files (*.txt)|*.txt";
                sfd.Title = "Зберегти результати сортування";
                sfd.FileName = "sorting_result.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    char[] invalidChars = Path.GetInvalidFileNameChars();
                    string fileNameOnly = Path.GetFileName(sfd.FileName);

                    if (string.IsNullOrWhiteSpace(fileNameOnly))
                    {
                        MessageBox.Show("Назва файлу не може бути порожньою.",
                                        "Помилка імені файлу",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Перевірка на заборонені символи у назві файлу
                    if (fileNameOnly.IndexOfAny(invalidChars) >= 0)
                    {
                        MessageBox.Show(
                            "Назва файлу містить заборонені символи!\n" +
                            "Будь ласка, не використовуйте такі символи:\n\\ / : * ? \" < > |",
                            "Помилка імені файлу",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                        return;
                    }

                    // Додатковий захист — перевірка на порожнє ім’я
                    if (string.IsNullOrWhiteSpace(fileNameOnly))
                    {
                        MessageBox.Show("Назва файлу не може бути порожньою.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    try
                    {
                        ResultSaver.SaveArrayToFile(sfd.FileName, lastSortedArray, lastResult, currentArray);
                        MessageBox.Show($" Результати збережено у файл:\n{sfd.FileName}",
                                        "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Помилка при збереженні файлу:\n{ex.Message}",
                                        "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // === Анімація ===
        private async void btnAnimate_Click(object sender, EventArgs e)
        {
            cancelRequested = false; // скидаємо прапорець при запуску нової анімації

            if (currentArray == null)
            {
                MessageBox.Show("Спочатку згенеруйте масив", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentArray.Length > 300)
            {
                MessageBox.Show("Анімація доступна лише для масивів до 300 елементів.\n" +
                                "Згенеруйте менший масив для перегляду кроків сортування.", "Обмеження анімації",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            string selected = cmbAlgorithm.SelectedItem.ToString();
            int[] copy = new int[currentArray.Length];
            Array.Copy(currentArray, copy, currentArray.Length);

            txtOutput.Clear();
            txtOutput.AppendText($"=== Анімація: {selected} ===\r\n\r\n");

            switch (selected)
            {
                case "QuickSort":
                    await AnimateQuickSort(copy, 0, copy.Length - 1);
                    break;
                case "HeapSort":
                    await AnimateHeapSort(copy);
                    break;
                case "SmoothSort":
                    await AnimateInsertionSort(copy);
                    break;
                case "IntroSort":
                    await AnimateIntroSort(copy, 0, copy.Length - 1, (int)(2 * Math.Log(copy.Length)));
                    break;
            }

            if (!cancelRequested)
                txtOutput.AppendText("\r\n Сортування завершено!\r\n");
            else
                txtOutput.AppendText("\r\n Анімацію зупинено користувачем.\r\n");
        }

        // === Порівняння ===
        private void btnCompare_Click(object sender, EventArgs e)
        {
            if (currentArray == null)
            {
                MessageBox.Show("Спочатку згенеруйте масив", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtOutput.Text = " Порівняння алгоритмів, зачекайте...\r\n";
            string resultText = experiment.CompareAll(currentArray);
            txtOutput.Text = "=== Порівняння алгоритмів ===\r\n\r\n" + resultText;
        }

        // === Очистити ===
        private void btnClear_Click(object sender, EventArgs e)
        {
            cancelRequested = true; // зупиняємо поточну анімацію
            txtOutput.Clear();      // очищаємо текстове поле
        }

        // === Показати весь масив ===
        private void btnShowFull_Click(object sender, EventArgs e)
        {
            if (currentArray == null)
            {
                MessageBox.Show("Спочатку згенеруйте масив!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtOutput.Clear();
            txtOutput.AppendText("=== Початковий масив ===\r\n");
            txtOutput.AppendText(string.Join(", ", currentArray) + "\r\n\r\n");

            if (lastSortedArray != null)
            {
                txtOutput.AppendText("=== Відсортований масив ===\r\n");
                txtOutput.AppendText(string.Join(", ", lastSortedArray));
            }
            else
            {
                txtOutput.AppendText("Масив ще не відсортований.");
            }
        }

        // === Анімації всіх алгоритмів ===

        private async Task AnimateQuickSort(int[] arr, int low, int high)
        {
            if (cancelRequested) return;

            if (low < high)
            {
                int p = Partition(arr, low, high);
                txtOutput.AppendText($"QuickSort: розбиття [{low}..{high}], pivot={arr[p]}\r\n");
                txtOutput.AppendText($"{string.Join(" ", arr.Take(Math.Min(20, arr.Length)))}\r\n\r\n");
                await Task.Delay(400);
                await AnimateQuickSort(arr, low, p - 1);
                await AnimateQuickSort(arr, p + 1, high);
            }
        }

        private async Task AnimateHeapSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                if (cancelRequested) return;
                Heapify(arr, n, i);
            }

            for (int i = n - 1; i > 0; i--)
            {
                if (cancelRequested) return;
                (arr[0], arr[i]) = (arr[i], arr[0]);
                txtOutput.AppendText($"HeapSort: переміщуємо максимум на позицію {i}\r\n");
                txtOutput.AppendText($"{string.Join(" ", arr.Take(Math.Min(20, arr.Length)))}\r\n\r\n");
                await Task.Delay(400);
                Heapify(arr, i, 0);
            }
        }

        private void Heapify(int[] arr, int n, int i)
        {
            int largest = i;
            int l = 2 * i + 1;
            int r = 2 * i + 2;
            if (l < n && arr[l] > arr[largest]) largest = l;
            if (r < n && arr[r] > arr[largest]) largest = r;
            if (largest != i)
            {
                (arr[i], arr[largest]) = (arr[largest], arr[i]);
                Heapify(arr, n, largest);
            }
        }

        private async Task AnimateInsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                if (cancelRequested) return;

                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    if (cancelRequested) return;
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;

                txtOutput.AppendText($"InsertionSort: вставлено {key}\r\n");
                txtOutput.AppendText($"{string.Join(" ", arr.Take(Math.Min(20, arr.Length)))}\r\n\r\n");
                await Task.Delay(300);
            }
        }

        private async Task AnimateIntroSort(int[] arr, int low, int high, int depth)
        {
            if (cancelRequested) return;

            if (low < high)
            {
                if (depth == 0)
                {
                    await AnimateHeapSort(arr);
                    return;
                }

                int p = Partition(arr, low, high);
                txtOutput.AppendText($"IntroSort: pivot={arr[p]} depth={depth}\r\n");
                txtOutput.AppendText($"{string.Join(" ", arr.Take(Math.Min(20, arr.Length)))}\r\n\r\n");
                await Task.Delay(400);

                await AnimateIntroSort(arr, low, p - 1, depth - 1);
                await AnimateIntroSort(arr, p + 1, high, depth - 1);
            }
        }

        private int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
                if (arr[j] <= pivot)
                {
                    i++;
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                }
            (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
            return i + 1;
        }
        // === Зміна типу генерації масиву ===
        private void cmbGenType_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}