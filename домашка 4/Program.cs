using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Упражнение 5.1: Наибольшее из двух чисел");
        Console.Write("Введите a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите b: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("Наибольшее = " + Max(a, b));
    }

    static int Max(int a, int b)
    {
        return a > b ? a : b;
    }
}