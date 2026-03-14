//Trương Văn Quang
//msv: 2415053122232
using System;
using System.Collections.Generic;
using System.Linq;

class Bai19
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 4, 5 };

        var max = numbers
                    .GroupBy(n => n)
                    .OrderByDescending(g => g.Count())
                    .First();

        Console.WriteLine("So xuat hien nhieu nhat: " + max.Key);
        Console.WriteLine("So lan xuat hien: " + max.Count());
    }
}