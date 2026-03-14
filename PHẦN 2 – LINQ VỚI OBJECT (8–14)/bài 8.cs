//Trương Văn Quang
//msv: 2415053122232
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Score { get; set; }
}

class Bai9
{
    static void Main()
    {
        List<Student> students = new List<Student>()
        {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=6},
            new Student{Id=3, Name="Chi", Score=9},
            new Student{Id=4, Name="Dung", Score=7}
            new Student{Id=5, Name="Quang", Score=5}
        };

        var names = students.Select(s => s.Name);

        Console.WriteLine("Danh sach ten sinh vien:");
        foreach (var n in names)
        {
            Console.Write(n + " ");
        }
    }
}