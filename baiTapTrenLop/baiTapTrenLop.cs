// Trương Văn Quang
// msv:2415053122232
using System;
using System.Collections.Generic;
using System.Linq;

class SinhVien
{
    public string Ten { get; set; }
    public int Tuoi { get; set; }
    public string Khoa { get; set; }
    public double DiemTB { get; set; }
    public int NamHoc { get; set; }
}

class Program
{
    static void Main()
    {
        List<SinhVien> ds = InitRandomSV(20);

        Console.WriteLine("Danh sach sinh vien:");
        foreach (var sv in ds)
        {
            Console.WriteLine($"{sv.Ten} | Tuoi:{sv.Tuoi} | Khoa:{sv.Khoa} | Diem:{sv.DiemTB} | Nam:{sv.NamHoc}");
        }

        Console.WriteLine("\n1. Max tuoi:");
        var maxTuoi = ds.Max(s => s.Tuoi);
        Console.WriteLine(maxTuoi);

        Console.WriteLine("Min tuoi:");
        var minTuoi = ds.Min(s => s.Tuoi);
        Console.WriteLine(minTuoi);

        Console.WriteLine("\n2. Kiem tra co SV khoa CNTT khong:");
        bool coCNTT = ds.Any(s => s.Khoa == "CNTT");
        Console.WriteLine(coCNTT ? "Co sinh vien CNTT" : "Khong co sinh vien CNTT");

        Console.WriteLine("\n3. Top 10 sinh vien diem cao nhat khoa CNTT:");
        var top10 = ds
            .Where(s => s.Khoa == "CNTT")
            .OrderByDescending(s => s.DiemTB)
            .Take(10);

        foreach (var sv in top10)
        {
            Console.WriteLine($"{sv.Ten} - {sv.DiemTB}");
        }

        Console.WriteLine("\n4. Bo qua sinh vien nam cuoi:");
        var chuaTotNghiep = ds.Where(s => s.NamHoc != 4);

        foreach (var sv in chuaTotNghiep)
        {
            Console.WriteLine($"{sv.Ten} | Nam {sv.NamHoc}");
        }
    }

    static List<SinhVien> InitRandomSV(int n)
    {
        Random rd = new Random();
        string[] ten = { "An", "Binh", "Cuong", "Dung", "Huy", "Khanh", "Linh", "Nam", "Phuc", "Trang" };
        string[] khoa = { "CNTT", "KinhTe", "DienTu", "CoKhi" };

        List<SinhVien> ds = new List<SinhVien>();

        for (int i = 0; i < n; i++)
        {
            SinhVien sv = new SinhVien();
            sv.Ten = ten[rd.Next(ten.Length)];
            sv.NamHoc = rd.Next(1, 5);
            sv.Tuoi = 17 + sv.NamHoc;
            sv.Khoa = khoa[rd.Next(khoa.Length)];
            sv.DiemTB = Math.Round(rd.NextDouble() * 10, 2);

            ds.Add(sv);
        }

        return ds;
    }
}