using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            MangSoNguyen msn = new MangSoNguyen();
            int n;
            Console.Write("Nhập vào số phần tử mảng = ");
            n = msn.NhapSoDuong();
            int[] a = new int[n];
            msn.NhapMang(a);
            Console.WriteLine("Mảng  vừa  nhập ");
            msn.InMang(a);
            Console.WriteLine("\nSố lớn nhất trong mảng {0}", msn.TimSoLonNhat(a));
            Console.WriteLine("\nSố nhỏ nhất trong mảng {0}", msn.TimSoNhoNhat(a));
            Console.WriteLine("\nTổng các phần tử trong mảng {0}", msn.TinhTong(a));
            Console.WriteLine("\nMang sau khi sắp tăng dần  ");
            msn.SapXepTangDan(a);
            msn.InMang(a);
            Console.ReadLine();
        }
    }
    internal class MangSoNguyen
    {
        //phuong thuc nhap mot so > 0
        public int NhapSoDuong()
        {
            int so;
            do
            {
                so = Convert.ToInt32(Console.ReadLine());
            } while (so <= 0);
            return so;
        }
        //phuong thuc nhap mot so
        public int NhapMotSo()
        {
            int so;
            so = Convert.ToInt32(Console.ReadLine());
            return so;
        }
        //phuong thuc nhap mang 
        public void NhapMang(int[] a)
        {
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write("a[{0}] = ", i);
                a[i] = Convert.ToInt32(Console.ReadLine());
            }
        }
        //phuong thuc in mang 
        public void InMang(int[] a)
        {
            for (int i = 0; i < a.Length; i++)
                Console.Write("  {0}", a[i]);
        }

        // phuong thuc tim gia tri lon nhat
        public int TimSoLonNhat(int[] a)
        {
            int i = 0, max = a[0];
            for (i = 1; i < a.Length; i++)
            {
                if (a[i] > max) max = a[i];
            }
            return max;
        }

        // phuong thuc tim gia tri nho nhat
        public int TimSoNhoNhat(int[] a)
        {
            int i = 0, max = a[0];
            for (i = 1; i < a.Length; i++)
            {
                if (a[i] < max) max = a[i];
            }
            return max;
        }

        // phuong thuc tinh tong cua mang
        public int TinhTong(int[] a)
        {
            int i, sum = 0;
            for (i = 0; i < a.Length; i++) sum += a[i];
            return sum;
        }

        // phuong thuc sap xep tang dan
        public void SapXepTangDan(int[] a)
        {
            int i, j, temp;
            for (i = 0; i < a.Length - 1; i++)
            {
                for (j = i + 1; j < a.Length; j++)
                {
                    if (a[i] > a[j])
                    {
                        temp = a[i];
                        a[i] = a[j];
                        a[j] = temp;
                    }
                }
            }
        }
    }
}