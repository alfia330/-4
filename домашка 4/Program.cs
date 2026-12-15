using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(" Упражнение 5.3: Факториал с checked ");
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        long result;
        if (Factorial(n, out result))
            Console.WriteLine($"{n}! = {result}");
        else
            Console.WriteLine("Переполнение!");
    }

    static bool Factorial(int n, out long result)
    {
        result = 1;
        try
        {
            checked
            {
                for (int i = 2; i <= n; i++)
                    result *= i;
            }
            return true;
        }
        catch (OverflowException)
        {
            result = 0;
            return false;
        }
    }
}