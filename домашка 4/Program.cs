using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(" ДЗ 5.2: Рекурсивный Фибоначчи ");
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"F({n}) = {Fib(n)}");
    }

    static int Fib(int n)
    {
        if (n <= 2) return 1;
        return Fib(n - 1) + Fib(n - 2);
    }
}