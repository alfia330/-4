using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(" Упражнение 5.4: Рекурсивный факториал");
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"{n}! = {Factorial(n)}");
    }

    static long Factorial(int n)
    {
        if (n <= 1) return 1;
        return n * Factorial(n - 1);
    }
}