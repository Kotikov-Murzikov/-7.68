
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        int[] h = new int[n];
        double v;

        for (int i = 0; i < n; i++)
            h[i] = int.Parse(Console.ReadLine());

        int c = 1;
        int f = h[0];

        for (int i = 1; i < n && h[i] == f; i++)
            c++;

        Console.WriteLine($"{c}");

    }
}