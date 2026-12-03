using System;

namespace Homework
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("--- Задание 1 ---");
            int[] temps = { -5, 0, 12, 26, 18, -1, 31 };

            foreach (int t in temps)
            {
                string res;

                if (t < 0)
                {
                    res = "Холодно, наденьте пуховик";
                }
                else if (t >= 0 && t <= 15)
                {
                    res = "Прохладно, нужна куртка";
                }
                else if (t >= 16 && t <= 25)
                {
                    res = "Тепло, хватит кофты";
                }
                else
                {
                    res = "Жарко, берите футболку";
                }
                Console.WriteLine("Температура: " + t + " -> " + res);
            }

            Console.WriteLine();


            Console.WriteLine("--- Задание 2 ---");
            for (int i = 1; i <= 30; i++)
            {

                if (i % 3 == 0 && i % 5 == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (i % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (i % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(i);
                }
            }

            Console.WriteLine();


            Console.WriteLine("--- Задание 3 ---");
            string secret = "csharpl23";
            int tries = 0;
            bool success = false;

            do
            {
                Console.Write("Введите пароль: ");
                string pass = Console.ReadLine();
                tries++;

                if (pass == secret)
                {
                    Console.WriteLine("Доступ разрешён");
                    success = true;
                }
                else
                {
                    Console.WriteLine("Неверный пароль. Попытка: " + tries);
                }

            } while (tries < 3 && success == false);

            if (success == false)
            {
                Console.WriteLine("Аккаунт заблокирован");
            }

            Console.WriteLine();


            Console.WriteLine("--- Задание 4 ---");
            int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };

            int max = numbers[0];
            int sum = 0;
            int count = 0;

            foreach (int num in numbers)
            {

                if (num > max)
                {
                    max = num;
                }


                if (num % 2 == 0)
                {
                    sum = sum + num;
                }


                if (num > 10 && num < 25)
                {
                    count++;
                }
            }
            Console.WriteLine("Максимальное число: " + max);
            Console.WriteLine("Сумма четных: " + sum);
            Console.WriteLine("Чисел от 10 до 25: " + count);

            Console.ReadKey();
        }
    }
}