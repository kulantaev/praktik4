using System;

namespace PracticalWork4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Изменение регистра строки через один символ");
            Console.Write("Введите строку: ");
            string inputString = Console.ReadLine();
            string resultString = ChangeCaseEveryOther(inputString);
            Console.WriteLine($"Результат: {resultString}");

            Console.WriteLine("2. Вывод чисел от 0 до введенного числа");
            Console.Write("Введите число (до 1000): ");
            if (int.TryParse(Console.ReadLine(), out int number) && number >= 0 && number <= 1000)
            {
                PrintNumbersUpTo(number);
            }
            else
            {
                Console.WriteLine("Ошибка: введите корректное число от 0 до 1000");
            }
            Console.WriteLine();

            Console.WriteLine("3. Массив с обратным порядком элементов");
            ProcessArray();
        }

        static string ChangeCaseEveryOther(string input)
        {
            char[] chars = input.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {

                if (char.IsLetter(chars[i]))
                {
                    if (i % 2 == 0)
                    {
                        chars[i] = char.ToUpper(chars[i]);
                    }
                    else
                    {
                        chars[i] = char.ToLower(chars[i]);
                    }
                }
            }

            return new string(chars);
        }
        static void PrintNumbersUpTo(int n)
        {
            Console.Write($"Числа от 0 до {n}: ");

            for (int i = 0; i <= n; i++)
            {
                Console.Write(i);
                if (i < n) Console.Write(" ");
            }
            Console.WriteLine();
        }

        static void ProcessArray()
        {
            int[] numbers = new int[5];

            Console.WriteLine("Введите 5 чисел:");

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Элемент {i + 1}: ");
                if (int.TryParse(Console.ReadLine(), out int num))
                {
                    numbers[i] = num;
                }
                else
                {
                    Console.WriteLine("Ошибка ввода! Будет установлено значение 0");
                    numbers[i] = 0;
                }
            }

            Console.Write("Исходный массив: ");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            Console.Write("Массив в обратном порядке: ");
            for (int i = numbers.Length - 1; i >= 0; i--)
            {
                Console.Write(numbers[i]);
                if (i > 0) Console.Write(" ");
            }
            Console.WriteLine();
        }
    }
}