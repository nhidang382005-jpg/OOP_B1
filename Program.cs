using OOP_B1;
using System;
namespace OOP_B1
{
    class Program
    {
        static void Main(string[] args)
        {

            Sinhvien sv = new Sinhvien();
            sv.DisplaySV();

            Sinhvien sv1 = new Sinhvien("2305HTTA002", "Tran Thi B", 20);
            sv1.DisplaySV();

            Sinhvien sv2 = new Sinhvien("2305HTTA003");
            sv2.DisplaySV();


            Sinhvien sv3 = new Sinhvien(21);
            sv3.DisplaySV();

            Sinhvien sv4 = new Sinhvien("2305HTTA004", "Doan Van C");
            sv4.DisplaySV();

            sv4.ChangeName("Tran Tien Dat");
            sv4.DisplaySV();


            string msv, ten;
            int tuoi;
            Sinhvien[] sinhvien = new Sinhvien[50];
            Console.WriteLine(" Nhap thong tin sinh vien ");

            int i = 0;
            do
            {
                Console.WriteLine("Nhap thong tin sinh vien  " + (i + 1));
                Console.Write("Nhap ma sv: ");
                msv = Console.ReadLine();

                Console.Write("Nhap ten sv: ");
                ten = Console.ReadLine();

                Console.Write("Nhap tuoi sv: ");
                tuoi = int.Parse(Console.ReadLine());


                sinhvien[i] = new Sinhvien(msv, ten, tuoi);
                i++;
            } while (i < 2);


            Console.WriteLine(" Danh sach vua nhap ");
            for (i = 0; i < 2; i++)
            {
                sinhvien[i].DisplaySV();
            }
        }
    }
}
