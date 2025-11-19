using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }     
    public string Name { get; set; } 
    public int Age { get; set; }     
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();

        // Nhap 5 hoc sinh
        Console.WriteLine("=== NHAP DANH SACH 5 HOC SINH ===");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"\nHoc sinh {i + 1}:");

            Console.Write("Nhap Id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Nhap Ten: ");
            string name = Console.ReadLine();

            Console.Write("Nhap Tuoi: ");
            int age = int.Parse(Console.ReadLine());

            students.Add(new Student { Id = id, Name = name, Age = age });
        }

        int choice;
        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. In danh sach hoc sinh");
            Console.WriteLine("2. Hoc sinh tuoi tu 15 den 18");
            Console.WriteLine("3. Hoc sinh ten bat dau bang A");
            Console.WriteLine("4. Tinh tong tuoi tat ca hoc sinh");
            Console.WriteLine("5. Hoc sinh co tuoi lon nhat");
            Console.WriteLine("6. Sap xep theo tuoi tang dan");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon chuc nang: ");
            choice = int.Parse(Console.ReadLine());

            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    Console.WriteLine("=== Danh sach hoc sinh ===");
                    foreach (var s in students)
                        Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
                    break;

                case 2:
                    Console.WriteLine("=== Hoc sinh tuoi 15 - 18 ===");
                    var tuoi1518 = students.Where(s => s.Age >= 15 && s.Age <= 18);
                    foreach (var s in tuoi1518)
                        Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
                    break;

                case 3:
                    Console.WriteLine("=== Hoc sinh ten bat dau bang A ===");
                    var tenA = students.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase));
                    foreach (var s in tenA)
                        Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
                    break;

                case 4:
                    Console.WriteLine("=== Tong tuoi tat ca hoc sinh ===");
                    int tong = students.Sum(s => s.Age);
                    Console.WriteLine($"Tong tuoi = {tong}");
                    break;

                case 5:
                    Console.WriteLine("=== Hoc sinh lon tuoi nhat ===");
                    int maxAge = students.Max(s => s.Age);
                    var lonNhat = students.Where(s => s.Age == maxAge);
                    foreach (var s in lonNhat)
                        Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
                    break;

                case 6:
                    Console.WriteLine("=== Danh sach sap xep tuoi tang dan ===");
                    var sapXep = students.OrderBy(s => s.Age);
                    foreach (var s in sapXep)
                        Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");
                    break;

                case 0:
                    Console.WriteLine("Thoat chuong trinh...");
                    break;

                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }

        } while (choice != 0);
    }
}
