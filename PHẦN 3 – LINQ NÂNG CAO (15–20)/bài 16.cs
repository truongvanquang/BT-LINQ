//Trương Văn Quang
//msv: 2415053122232
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<double> Scores { get; set; }
}

class Bai17
{
    static void Main()
    {
        Student sv = new Student()
        {
            Id = 1,
            Name = "An",
            Scores = new List<double>() { 8, 7.5, 9, 6.5 }
        };

        double diemTB = sv.Scores.Average();

        Console.WriteLine("Sinh vien: " + sv.Name);
        Console.WriteLine("Diem trung binh: " + diemTB);
    }
}