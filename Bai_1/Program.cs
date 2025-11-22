using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Show the messages in Vietnamese 
            //Messages = Notices = Informs - ./..

            Console.OutputEncoding = Encoding.UTF8;

            //Declare
            TimSoLonNhat tsln = new TimSoLonNhat();
            int a, b, c, max;

            //Implementation

            //1. Enter the variables: a,b,c

            Console.Write("Nhập a = ");
            a = tsln.Nhap();

            Console.Write("Nhap b = ");
            b = tsln.Nhap();

            Console.Write("Nhap c = ");
            c = tsln.Nhap();

            //Tim so lon nhat
            max = tsln.TimMax(a, b, c);
            Console.Write("So lon nhat trong 3 so {0} {1} {2} la {3}", a, b, c, max);
            Console.ReadLine();

        }
        internal class TimSoLonNhat
        {
            public int Nhap()
            {
                int so;
                so = Convert.ToInt32(Console.ReadLine());
                return so;
            }

            public int TimMax(int so1, int so2, int so3)
            {
                int max;
                max = so1 > so2 ? so1 : so2;
                max = max > so3 ? max : so3;
                return max;
            }
        }
    }
}