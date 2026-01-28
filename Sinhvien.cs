using System;

namespace OOP_B1
{
    internal class Sinhvien
    {
        public string msv = "";
        public string hoten = "";
        public int tuoi = 0;

       
        public Sinhvien()
        {
            msv = "2305HTTA001";
            hoten = "Nguyen Van A";
            tuoi = 20;
        }

        public Sinhvien(string _msv)
        {
            msv = _msv;
        }

        public Sinhvien(string _msv, string _hoten)
        {
            msv = _msv;
            hoten = _hoten;
        }

        public Sinhvien(int _tuoi)
        {
            tuoi = _tuoi;
        }

        public Sinhvien(string _msv, string _hoten, int _tuoi)
        {
            msv = _msv;
            hoten = _hoten;
            tuoi = _tuoi;
        }

        public void DisplaySV()
        {
            Console.WriteLine("Msv: " + msv);
            Console.WriteLine("Ho ten: " + hoten);
            Console.WriteLine("Tuoi: " + tuoi);
            Console.WriteLine("");
        }

        public void ChangeName(string _newName)
        {
            hoten = _newName;
        }

        public int GetSVTuoi()
        {
            return tuoi;
        }
    }
}