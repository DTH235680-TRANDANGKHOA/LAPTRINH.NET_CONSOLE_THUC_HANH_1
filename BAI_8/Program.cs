using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PhuongTrinhBac2 b2 = new PhuongTrinhBac2();
            b2.TinhNghiem();
            b2.Display();
            Console.ReadLine();
        }
    }
    internal class PhuongTrinhBac2
    {
        private int _soA;
        private int _soB;
        private int _soC;

        //Constructor
        public PhuongTrinhBac2()
        {
            SoA = 0;
            SoB = 0;
            SoC = 0;
        }

        public PhuongTrinhBac2(int soA, int soB, int soC)
        {
            SoA = soA;
            SoB = soB;
            SoC = soC;

        }

        //Methods
        //get-set
        public int SoA
        {
            get { return _soA; }
            set { _soA = value; }
        }

        public int SoB
        {
            get { return _soB; }
            set { _soB = value; }
        }
        public int SoC
        {
            get { return _soC; }
            set { _soC = value; }
        }

        // Input
        public void Input()
        {
            Console.Write(" \t -So A:");
            SoA = Convert.ToInt32(Console.ReadLine());
            Console.Write(" \t -So B:");
            SoB = Convert.ToInt32(Console.ReadLine());
            Console.Write(" \t -So C:");
            SoC = Convert.ToInt32(Console.ReadLine());
        }

        // Method to calculate the roots of the quadratic equation
        public void TinhNghiem()
        {
            double delta = SoB * SoB - 4 * SoA * SoC;  // Discriminant

            if (SoA == 0)
            {
                Console.WriteLine("This is not a quadratic equation.");
                return;
            }

            if (delta > 0)
            {
                double x1 = (-SoB + Math.Sqrt(delta)) / (2 * SoA);  // First root
                double x2 = (-SoB - Math.Sqrt(delta)) / (2 * SoA);  // Second root
                Console.WriteLine($"The equation has two distinct real roots: x1 = {x1}, x2 = {x2}");
            }
            else if (delta == 0)
            {
                double x = -SoB / (2 * SoA);  // Single root
                Console.WriteLine($"The equation has one real root: x = {x}");
            }
            else
            {
                Console.WriteLine("The equation has no real roots.");
            }
        }

        // Method to display the results
        public void Display()
        {
            Console.WriteLine($"Ket qua phuong trinh bac 2: {SoA}x^2 + {SoB}x + {SoC} = 0");
        }
    }
}