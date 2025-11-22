using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b, c;
            TamGiac tg = new TamGiac();
            Console.Write("Nhap chieu dai 3 canh tam giac:\n");
            tg.Input();
            tg.phanLoaiTamGiac();
            tg.tinhChuVi();
            tg.tinhDienTich();
            Console.WriteLine("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}", "Canh1", "Canh2", "Canh3", "ChuVi", "DienTich", "LoaiTamGiac");
            tg.display();
            Console.ReadLine();
        }
    }

    internal class TamGiac
    {
        private int _canh1;
        private int _canh2;
        private int _canh3;

        private int _chuVi;
        private float _dienTich;
        private string _loaiTamGiac;

        public TamGiac()
        {
            Canh1 = 2;
            Canh2 = 3;
            Canh3 = -5;
        }

        public TamGiac(int a, int b, int c)
        {
            Canh1 = a;
            Canh2 = b;
            Canh3 = c;
        }

        // Getter & Setter
        public int Canh1
        {
            get { return _canh1; }
            set { _canh1 = value; }

        }
        public int Canh2
        {
            get { return _canh2; }
            set { _canh2 = value; }
        }
        public int Canh3
        {
            get { return _canh3; }
            set { _canh3 = value; }
        }

        public string GetLoaiTamGiac()
        { return _loaiTamGiac; }

        public void SetLoaiTamGiac(string value)
        { _loaiTamGiac = value; }

        // Input
        public void Input()
        {
            int temp = 0;
            Console.Write(" \t -Canh 1:");
            temp = Convert.ToInt32(Console.ReadLine());
            while (temp < 0)
            {
                Console.Write(" \t !!! Do dai cua canh tam giac phai lon hon 0");
                temp = Convert.ToInt32(Console.ReadLine());
            }
            Canh1 = temp;
            Console.Write(" \t -Canh 2:");
            temp = Convert.ToInt32(Console.ReadLine());
            while (temp < 0)
            {
                Console.Write(" \t !!! Do dai cua canh tam giac phai lon hon 0");
                temp = Convert.ToInt32(Console.ReadLine());
            }
            Canh2 = temp;
            Console.Write(" \t -Canh 3:");
            temp = Convert.ToInt32(Console.ReadLine());
            while (temp < 0)
            {
                Console.Write(" \t !!! Do dai cua canh tam giac phai lon hon 0");
                temp = Convert.ToInt32(Console.ReadLine());
            }
            Canh3 = temp;
        }

        public int ChuVi
        {
            get { return _chuVi; }
            set { _chuVi = value; }
        }
        public float DienTich
        {
            get { return _dienTich; }
            set
            {
                _dienTich = value;
            }

        }

        public string LoaiTamGiac
        {
            get { return _loaiTamGiac; }
            set { _loaiTamGiac = value; }

        }

        public void tinhChuVi()
        {
            ChuVi = this.Canh1 + this.Canh2 + this.Canh3;
        }

        public void tinhDienTich()
        {
            float p = (float)(ChuVi / 2.0);
            DienTich = (float)Math.Sqrt(p * (p - (float)Canh1) * (p - (float)Canh2) * (p - (float)Canh3));
        }

        public void phanLoaiTamGiac()
        {
            if (Canh1 == Canh2 && Canh2 == Canh3)
            {
                SetLoaiTamGiac("Tam Giac Deu");
            }
            else if (Canh1 == Canh2 || Canh1 == Canh3 || Canh2 == Canh3)
            {
                SetLoaiTamGiac("Tam Giac Can");
            }
            else if (
                Math.Sqrt(Canh1 * Canh1 + Canh2 * Canh2) == Canh3
                || Math.Sqrt(Canh1 * Canh1 + Canh3 * Canh3) == Canh2
                || Math.Sqrt(Canh2 * Canh2 + Canh3 * Canh3) == Canh1
               )
            {
                SetLoaiTamGiac("Tam Giac Vuong");
            }
            else
            {
                SetLoaiTamGiac("Tam Giac Thuong");
            }
        }

        public void display()
        {
            Console.WriteLine("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}", this.Canh1, this.Canh2, this.Canh3, this.ChuVi, this.DienTich, this.LoaiTamGiac);
        }
    }
}