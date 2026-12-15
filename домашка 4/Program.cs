using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(" Упражнение 5.2: Обмен по ссылке");
        int a = 1, b = 2;

        Console.WriteLine($"До:    a={a}, b={b}");
        Swap(ref a, ref b);
        Console.WriteLine($"После: a={a}, b={b}");
    }

    static void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }
}