// trương văn quang
//msv:2415053122232
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 5, 1 };

        var giamDan = numbers.OrderByDescending(n => n);

        Console.WriteLine("Danh sach giam dan:");
        foreach (var n in giamDan)
        {
            Console.Write(n + " ");
        }
    }
}