using System;
using Enum;


namespace Latypova3
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Упражнение 1");
            int[] numbers = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Введите число {i + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out numbers[i]))
                {
                    Console.WriteLine("Ошибка! Введите целое число.");
                    Console.Write($"Введите число {i + 1}: ");
                }
            }
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                if (numbers[i] > numbers[i + 1])
                {
                    Console.WriteLine($"Последовательность нарушена на {i + 2}-м числе ({numbers[i + 1]})");
                    break;
                }
                if (i == numbers.Length - 2)
                {
                    Console.WriteLine("Последовательность упорядочена по возрастанию.");
                }
            }
            Console.WriteLine("Упражнение 2");
            Console.Write("Введите номер карты (6–14): ");
            try
            {
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int k))
                {
                    Console.WriteLine("Ошибка! Нужно ввести целое число.");
                }
                else if (k < 6 || k > 14)
                {
                    throw new ArgumentOutOfRangeException("", "Ошибка! Номер карты должен быть от 6 до 14.");
                }
                else
                {
                    string cardName;
                    switch (k)
                    {
                        case 6:
                            cardName = "шестерка";
                            break;
                        case 7:
                            cardName = "семерка";
                            break;
                        case 8:
                            cardName = "восьмерка";
                            break;
                        case 9:
                            cardName = "девятка";
                            break;
                        case 10:
                            cardName = "десятка";
                            break;
                        case 11:
                            cardName = "валет";
                            break;
                        case 12:
                            cardName = "дама";
                            break;
                        case 13:
                            cardName = "король";
                            break;
                        case 14:
                            cardName = "туз";
                            break;
                        default:
                            cardName = "неизвестная карта";
                            break;
                    }
                    Console.WriteLine($"Карта с номером {k} — {cardName}");
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Программа завершила проверку карты.");
            }

            Console.WriteLine("Упражнение 3");
            Console.Write("Введите строку: ");
            string inputString = Console.ReadLine();
            string normalized = inputString.ToLower();
            string resultString;
            switch (normalized)
            {
                case "jabroni":
                    resultString = "Patron Teqqula";
                    break;
                case "school counselor":
                    resultString = "Anything with Alcohol";
                    break;
                case "programmer":
                    resultString = "Hipster Craft Beer";
                    break;
                case "bike gang member":
                    resultString = "Moonshine";
                    break;
                case "politician":
                    resultString = "Your tax dollars";
                    break;
                case "rapper":
                    resultString = "Cristal";
                    break;
                default:
                    resultString = "Beer";
                    break;
            }
            Console.WriteLine(resultString);

            Console.WriteLine("Упражнение 4");
            Console.Write("Введите номер дня недели (1–7): ");
            string inputDayOfWeek = Console.ReadLine();
            if (int.TryParse(inputDayOfWeek, out int dayNumber))
            {
                if (dayNumber >= 1 && dayNumber <= 7)
                {
                    WeekDay day = (WeekDay)dayNumber; 
                    string resultDay = new string(GetDayName(day));
                    Console.WriteLine($"День недели: {resultDay}");
                }
                else
                {
                    Console.WriteLine("Ошибка! Нужно ввести число от 1 до 7.");
                }
            }
            else
            {
                Console.WriteLine("Ошибка! Нужно ввести целое число.");
            }
            static string GetDayName(WeekDay day)
            {
                switch (day)
                {
                    case WeekDay.Monday: return "Понедельник";
                    case WeekDay.Tuesday: return "Вторник";
                    case WeekDay.Wednesday: return "Среда";
                    case WeekDay.Thursday: return "Четверг";
                    case WeekDay.Friday: return "Пятница";
                    case WeekDay.Saturday: return "Суббота";
                    case WeekDay.Sunday: return "Воскресенье";
                    default: return "Неизвестный день";
                }
            }
            Console.WriteLine("Упражнение 5");
            string[] toys = { "Teddy bear", "Hello Kitty", "Car", "Barbie doll", "Lego", "Hello Kitty", "Robot" };
            int bagCount = 0;
            foreach (string toy in toys)
            {
                if (toy == "Hello Kitty" || toy == "Barbie doll")
                {
                    bagCount++;
                }
            }
            Console.WriteLine($"Всего кукол в сумке: {bagCount}");


        }

    }
}
