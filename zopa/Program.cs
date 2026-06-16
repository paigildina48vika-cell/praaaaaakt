using System;

namespace CalculatorProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            double num1, num2;
            char operation;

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

            Console.WriteLine("Введите операцию (+, -, *, /):");
            string opInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(opInput) || opInput.Length != 1 ||
                !"+-*/".Contains(opInput))
            {
                Console.WriteLine("Некорректная операция.");
                return;
            }
            operation = opInput[0];

            double result;
            switch (operation)
            {
                case '+':
                    result = Add(num1, num2);
                    Console.WriteLine($"Результат: {num1} + {num2} = {result}");
                    break;
                case '-':
                    result = Subtract(num1, num2);
                    Console.WriteLine($"Результат: {num1} - {num2} = {result}");
                    break;
                case '*':
                    result = Multiply(num1, num2);
                    Console.WriteLine($"Результат: {num1} * {num2} = {result}");
                    break;
                case '/':
                    if (IsZero(num2))
                    {
                        Console.WriteLine("Ошибка: деление на ноль невозможно.");
                    }
                    else
                    {
                        result = Divide(num1, num2);
                        Console.WriteLine($"Результат: {num1} / {num2} = {result}");
                    }
                    break;
                default:
                    Console.WriteLine("Некорректная операция.");
                    break;
            }
        }

        static double Add(double a, double b)
        {
            return a + b;
        }

        static double Subtract(double a, double b)
        {
            return a - b;
        }

        static double Multiply(double a, double b)
        {
            return a * b;
        }

        static double Divide(double a, double b)
        {
            return a / b;
        }

        static bool IsZero(double number)
        {
            const double epsilon = 1e-10;
            return Math.Abs(number) < epsilon;
        }
    }
}