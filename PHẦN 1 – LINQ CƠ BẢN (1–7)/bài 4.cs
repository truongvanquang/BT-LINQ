// trương văn quang
//msv:2415053122232
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

        var binhPhuong = numbers.Select(n => n * n);

        Console.WriteLine("Binh phuong cac so:");
        foreach (var n in binhPhuong)
        {
            Console.Write(n + " ");
        }
    }
}