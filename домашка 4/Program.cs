using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(" ДЗ 5.1: НОД (алгоритм Евклида) ");

        Console.WriteLine("НОД(48, 18) = " + GCD(48, 18));
        Console.WriteLine("НОД(48, 18, 12) = " + GCD(48, 18, 12));
    }

    static int GCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
    static int GCD(int a, int b, int c)
    {
        return GCD(GCD(a, b), c);
    }
}