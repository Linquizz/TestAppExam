using System;
using TestAppExam;
namespace MyApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            int count;
            Console.Write("Введите количество желаемых операций: ");
            count = int.Parse(Console.ReadLine());
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("Выберите операцию: 1 - Сложение, 2 - Вычитание, 3 - Умножение");
                int operation = int.Parse(Console.ReadLine());
                Console.Write("Введите первое число: ");
                int a = int.Parse(Console.ReadLine());
                Console.Write("Введите второе число: ");
                int b = int.Parse(Console.ReadLine());
                Calculator calculator = new Calculator();
                int result = 0;
                switch (operation)
                {
                    case 1:
                        result = calculator.Add(a, b);
                        break;
                    case 2:
                        result = calculator.Subtract(a, b);
                        break;
                    case 3:
                        result = calculator.Multiply(a, b);
                        break;
                    default:
                        Console.WriteLine("Неверная операция.");
                        continue;
                }
                Console.WriteLine($"Результат: {result}");
                File.AppendText("results.txt").WriteLine($"Операция: {operation}, Числа: {a}, {b}, Результат: {result}");
                Console.WriteLine("Результат сохранен в файл" + Path.GetFileName("results.txt"));
            }
        }
    }
}