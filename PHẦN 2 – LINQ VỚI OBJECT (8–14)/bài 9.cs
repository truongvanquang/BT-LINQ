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

class Bai10
{
    static void Main()
    {
        List<Student> students = new List<Student>()
        {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=6},
            new Student{Id=3, Name="Chi", Score=9},
            new Student{Id=4, Name="Dung", Score=7}
            new Student{Id=5, Name="Dung", Score=5}
        };

        var sapXep = students.OrderByDescending(s => s.Score);

        Console.WriteLine("Sap xep theo diem giam dan:");
        foreach (var s in sapXep)
        {
            Console.WriteLine(s.Name + " - " + s.Score);
        }
    }
}