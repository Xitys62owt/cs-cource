using System;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лучший калькулятор v1039348.12342");

            while (true)
            {
                Console.WriteLine("Введите первое число или 'q' для выхода: ");
                double num1 = GetNumber();
                if (double.IsNaN(num1))
                    break;

                Console.Write("Введите операцию (+, -, *, /) или 'q' для выхода: ");
                char operation = GetOperation();
                if (operation == 'q')
                    break;

                Console.WriteLine("Введите второе число или 'q' для выхода: ");
                double num2 = GetNumber();
                if (double.IsNaN(num2))
                    break;

                double result = 0;
                bool error = false;

                switch (operation)
                {
                    case '+':
                        result = num1 + num2;
                        break;
                    case '-':
                        result = num1 - num2;
                        break;
                    case '*':
                        result = num1 * num2;
                        break;
                    case '/':
                        if (num2 == 0)
                        {
                            Console.WriteLine("Хорошая идея, но не");
                            error = true;
                        }
                        else
                        {
                            result = num1 / num2;
                        }
                        break;
                    default:
                        Console.WriteLine("Некорректный ввод");
                        error = true;
                        break;
                }

                if (!error)
                {
                    Console.WriteLine($"Результат: {num1} {operation} {num2} = {result}");
                }

                Console.WriteLine();
            }

            Console.WriteLine("Программа завершена");
        }

        static double GetNumber()
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (input == null)
                    return double.NaN;

                input = input.Trim();
                if (input.ToLower() == "q")
                   return double.NaN; 
                if (double.TryParse(input, out double number))
                    return number;

                Console.WriteLine("Некорректный ввод, введите число или 'q' для выхода");
            }
        }

        static char GetOperation()
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (input == null)
                    return 'q';

                input = input.Trim();
                if (input.ToLower() == "q")
                   return 'q'; 
                if (input.Length == 1 && (input[0] == '+' || input[0] == '-' || input[0] == '*' || input[0] == '/'))
                    return input[0];

                Console.WriteLine("Некорректный ввод, введите +, -, *, / или 'q' для выхода");
            }
        }
    }
}