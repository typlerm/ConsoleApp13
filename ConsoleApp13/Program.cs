using System;

namespace Lab6_Variant5
{
    class Program
    {
        
        static int BinarySearch(char[] array, char value)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (array[mid] == value)
                    return mid;
                else if (array[mid] < value)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Лабораторна робота №6. Варіант 5 (масив символів char) ===\n");

            
            int size = 0;
            while (true)
            {
                Console.Write("Введіть розмір масиву (ціле додатне число): ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out size) && size > 0)
                    break;
                Console.WriteLine("Помилка: введіть коректне додатне ціле число.");
            }

            char[] array = new char[size];

            
            Console.WriteLine($"Введіть рядок із {size} символів (або введіть кожен символ окремо):");
            string? line = Console.ReadLine();
           
            if (string.IsNullOrEmpty(line))
                line = "";

            for (int i = 0; i < size; i++)
            {
                if (i < line.Length)
                {
                    array[i] = line[i];
                }
                else
                {
                    Console.Write($"Введіть символ #{i + 1}: ");
                    string? ch = Console.ReadLine();
                    array[i] = (ch != null && ch.Length > 0) ? ch[0] : '?';
                }
            }

            
            Console.WriteLine("\nПочатковий масив (невідсортований):");
            Console.WriteLine(string.Join(", ", array));

            
            char searchValue = ' ';
            while (true)
            {
                Console.Write("\nВведіть символ для пошуку: ");
                string? searchInput = Console.ReadLine();
                if (!string.IsNullOrEmpty(searchInput) && searchInput.Length > 0)
                {
                    searchValue = searchInput[0];
                    break;
                }
                Console.WriteLine("Помилка: введіть хоча б один символ.");
            }

            
            Console.WriteLine("\n--- Пошук у невідсортованому масиві (методи Array) ---");

            int indexUnsorted = Array.IndexOf(array, searchValue);
            if (indexUnsorted >= 0)
                Console.WriteLine($"Array.IndexOf: символ '{searchValue}' знайдено на позиції {indexUnsorted + 1} (індекс {indexUnsorted})");
            else
                Console.WriteLine($"Array.IndexOf: символ '{searchValue}' НЕ знайдено");

            char[] lessElements = Array.FindAll(array, c => c < searchValue);
            if (lessElements.Length > 0)
                Console.WriteLine($"Символи, менші за '{searchValue}': {string.Join(", ", lessElements)}");
            else
                Console.WriteLine($"Немає символів, менших за '{searchValue}'");

            
            Array.Sort(array);
            Console.WriteLine("\n--- Відсортований масив ---");
            Console.WriteLine(string.Join(", ", array));

            
            int customIndex = BinarySearch(array, searchValue);
            Console.WriteLine("\n--- Власний бінарний пошук (у відсортованому масиві) ---");
            if (customIndex >= 0)
                Console.WriteLine($"Результат: символ '{searchValue}' знайдено на індексі {customIndex} (позиція {customIndex + 1})");
            else
                Console.WriteLine($"Результат: символ '{searchValue}' не знайдено");

            
            int builtInIndex = Array.BinarySearch(array, searchValue);
            Console.WriteLine($"\n(Для довідки: вбудований Array.BinarySearch повернув {builtInIndex})");

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.WriteLine("Кустков Ерік");
            Console.ReadKey();
        }
    }
}