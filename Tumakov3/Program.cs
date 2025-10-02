using System;

namespace Tumakov3
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Упражнения 4.1 и 4.2");
            Console.Write("Введите номер дня (1–365): ");
            string inputNumber = Console.ReadLine();
            if (int.TryParse(inputNumber, out int CorrectNumber))
            {
                if (CorrectNumber >= 1 && CorrectNumber <= 365)
                {
                    DateTime start = new DateTime(2023, 1, 1);
                    DateTime result = start.AddDays(CorrectNumber - 1);
                    Console.WriteLine($"{result.Day} {result:MMMM}");
                }
                else
                {
                    Console.WriteLine("Ошибка! Нужно число от 1 до 365.");
                }
            }
            else
            {
                Console.WriteLine("Ошибка! Нужно ввести целое число.");
            }

            Console.WriteLine("Домашнее задание 4.1");
            Console.Write("Введите год: ");
            string yearInput = Console.ReadLine();
            if (int.TryParse(yearInput, out int year) && year > 0)
            {
                bool isLeap = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
                Console.WriteLine($"Год {year} - {(isLeap ? "високосный" : "невисокосный")}");
                int maxDays = isLeap ? 366 : 365;
                Console.Write($"Введите номер дня (1–{maxDays}): ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int n))
                {
                    if (n >= 1 && n <= maxDays)
                    {
                        DateTime start = new DateTime(year, 1, 1);
                        DateTime result = start.AddDays(n - 1);
                        Console.WriteLine($"{result.Day} {result:MMMM}");
                    }
                    else
                    {
                        Console.WriteLine($"Ошибка! В {year}-м году число должно быть от 1 до {maxDays}.");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка! Нужно ввести целое число.");
                }
            }
            else
            {
                Console.WriteLine("Ошибка! Нужно ввести корректный год.");
            }
        }
    }
}
