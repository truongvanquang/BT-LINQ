//Trương Văn Quang
//msv: 2415053122232
using System;
using System.Collections.Generic;
using System.Linq;

class Bai15
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

        var unique = numbers.Distinct();

        Console.WriteLine("Danh sach sau khi loai bo trung:");

        foreach (var n in unique)
        {
            Console.Write(n + " ");
        }
    }
}