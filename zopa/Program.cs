using System;

namespace CalculatorProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            double num1, num2;

            Console.WriteLine("Введите первое число:");
            while (!double.TryParse(Console.ReadLine(), out num1))
            {
                Console.WriteLine("Некорректный ввод. Пожалуйста, введите число:");
            }

            Console.WriteLine("Введите второе число:");
            while (!double.TryParse(Console.ReadLine(), out num2))
            {
                Console.WriteLine("Некорректный ввод. Пожалуйста, введите число:");
            }

            double sum = num1 + num2;
            Console.WriteLine($"Сумма: {num1} + {num2} = {sum}");

            double difference = num1 - num2;
            Console.WriteLine($"Разность: {num1} - {num2} = {difference}");

            double product = num1 * num2;
            Console.WriteLine($"Произведение: {num1} * {num2} = {product}");

            if (IsZero(num2))
            {
                Console.WriteLine("Ошибка: деление на ноль невозможно.");
            }
            else
            {
                double quotient = Divide(num1, num2);
                Console.WriteLine($"Частное: {num1} / {num2} = {quotient}");
            }
        }

        static bool IsZero(double number)
        {
            const double epsilon = 1e-10;
            return Math.Abs(number) < epsilon;
        }

        static double Divide(double a, double b)
        {
            return a / b;
        }
    }
}