using System;
using System.Globalization;

namespace Praktos4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Комплексное консольное приложение.\n");

            Task1_LastNegativeIndex();
            Console.WriteLine(new string('-', 50));

            Task2_EqualPairsCount();
            Console.WriteLine(new string('-', 50));

            Task3_UniqueElements();
            Console.WriteLine(new string('-', 50));

            Task4_SwapOddEven();
            Console.WriteLine(new string('-', 50));

            Task5_EvenNumbersDescending();
            Console.WriteLine(new string('-', 50));

            Task6_IncreasingRuns();
            Console.WriteLine(new string('-', 50));

            Task7_SumRangeKtoL();
            Console.WriteLine(new string('-', 50));

            Task8_MatrixFindFour();

            Console.WriteLine("\nРабота программы завершена. Нажмите любую клавишу для выхода.");
            Console.ReadKey();
        }

        static void Task1_LastNegativeIndex()
        {
            Console.WriteLine("1. Последний отрицательный элемент");
            int n = ReadInt("Введите размер массива N: ");
            if (n <= 0)
            {
                Console.WriteLine("Ошибка: размер массива должен быть натуральным числом.");
                return;
            }

            int[] array = ReadArray(n);
            PrintArray(array);

            int lastIndex = -1;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] < 0)
                    lastIndex = i;
            }

            if (lastIndex >= 0)
                Console.WriteLine($"Номер последнего отрицательного элемента: {lastIndex} (значение {array[lastIndex]}).");
            else
                Console.WriteLine("В массиве нет отрицательных элементов.");
        }

        static void Task2_EqualPairsCount()
        {
            Console.WriteLine("\n2. Пары равных элементов");
            int n = ReadInt("Введите размер массива N: ");
            if (n <= 0)
            {
                Console.WriteLine("Ошибка: размер массива должен быть натуральным числом.");
                return;
            }

            int[] array = ReadArray(n);
            PrintArray(array);

            int pairs = 0;
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[i] == array[j])
                        pairs++;
                }
            }

            Console.WriteLine($"Количество пар равных элементов: {pairs}.");
        }

        static void Task3_UniqueElements()
        {
            Console.WriteLine("\n3. Неповторяющиеся элементы");
            int n = ReadInt("Введите размер массива N: ");
            if (n <= 0)
            {
                Console.WriteLine("Ошибка: размер массива должен быть натуральным числом.");
                return;
            }

            int[] array = ReadArray(n);
            PrintArray(array);

            Console.Write("Элементы, встречающиеся только один раз:");
            bool found = false;

            for (int i = 0; i < array.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < array.Length; j++)
                {
                    if (array[i] == array[j])
                        count++;
                }

                if (count == 1)
                {
                    Console.Write($" {array[i]}");
                    found = true;
                }
            }

            if (!found)
                Console.Write(" таких элементов нет.");
            Console.WriteLine();
        }

        static void Task4_SwapOddEven()
        {
            Console.WriteLine("\n4. Обмен элементов на чётных и нечётных местах");
            int n = ReadInt("Введите размер массива N: ");
            if (n <= 0)
            {
                Console.WriteLine("Ошибка: размер массива должен быть натуральным числом.");
                return;
            }

            int[] array = ReadArray(n);
            PrintArray(array);

            for (int i = 0; i + 1 < array.Length; i += 2)
            {
                int temp = array[i];
                array[i] = array[i + 1];
                array[i + 1] = temp;
            }

            Console.Write("Массив после обмена:");
            PrintArray(array);
        }

        static void Task5_EvenNumbersDescending()
        {
            Console.WriteLine("\n5. Чётные числа в порядке убывания индексов");
            int n = ReadInt("Введите размер массива N: ");
            if (n <= 0)
            {
                Console.WriteLine("Ошибка: размер массива должен быть натуральным числом.");
                return;
            }

            int[] array = ReadArray(n);
            PrintArray(array);

            Console.Write("Чётные числа:");
            int count = 0;

            for (int i = array.Length - 1; i >= 0; i--)
            {
                if (array[i] % 2 == 0)
                {
                    Console.Write($" {array[i]}");
                    count++;
                }
            }

            Console.WriteLine($"\nКоличество чётных чисел: {count}.");
        }

        static void Task6_IncreasingRuns()
        {
            Console.WriteLine("\n6. Участки возрастания");
            int n = ReadInt("Введите размер массива N: ");
            if (n <= 0)
            {
                Console.WriteLine("Ошибка: размер массива должен быть натуральным числом.");
                return;
            }

            int[] array = ReadArray(n);
            PrintArray(array);

            int runs = 0;
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > array[i - 1] && (i == 1 || array[i - 1] <= array[i - 2]))
                    runs++;
            }

            Console.WriteLine($"Количество участков возрастания: {runs}.");
        }

        static void Task7_SumRangeKtoL()
        {
            Console.WriteLine("\n7. Сумма элементов с номерами от K до L");
            int n = ReadInt("Введите размер массива N: ");
            if (n <= 0)
            {
                Console.WriteLine("Ошибка: размер массива должен быть натуральным числом.");
                return;
            }

            int[] array = ReadArray(n);
            PrintArray(array);

            int k = ReadInt("Введите K (от 1 до N): ");
            int l = ReadInt("Введите L (от K до N): ");

            if (k < 1 || l > n || k > l)
            {
                Console.WriteLine("Ошибка: должно выполняться условие 1 <= K <= L <= N.");
                return;
            }

            long sum = 0;
            int count = 0;
            for (int i = k - 1; i <= l - 1; i++)
            {
                sum += array[i];
                count++;
            }

            Console.WriteLine($"Сумма элементов с номерами {k} по {l}: {sum}.");
            Console.WriteLine($"Количество элементов: {count}.");
        }

        static void Task8_MatrixFindFour()
        {
            Console.WriteLine("\n8. Матрица: строки с числом 4");
            int m = ReadInt("Введите количество строк M: ");
            int n = ReadInt("Введите количество столбцов N: ");

            if (m <= 0 || n <= 0)
            {
                Console.WriteLine("Ошибка: размеры матрицы должны быть натуральными числами.");
                return;
            }

            Random random = new Random();
            int[,] matrix = new int[m, n];

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = random.Next(0, 21);
                }
            }

            Console.WriteLine("Матрица:");
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write($"{matrix[i, j],4}");
                Console.WriteLine();
            }

            Console.Write("Число 4 встречается в строках: ");
            bool found = false;
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (matrix[i, j] == 4)
                    {
                        Console.Write($"{i} ");
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
                Console.Write("нет ни в одной строке.");
            Console.WriteLine();
        }

        static int[] ReadArray(int n)
        {
            int[] array = new int[n];
            for (int i = 0; i < n; i++)
                array[i] = ReadInt($"Введите элемент №{i}: ");
            return array;
        }

        static void PrintArray(int[] array)
        {
            Console.Write("Массив:");
            foreach (int value in array)
                Console.Write($" {value}");
            Console.WriteLine();
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int result))
                    return result;

                Console.WriteLine("Некорректный ввод. Пожалуйста, введите целое число.");
            }
        }
    }
}