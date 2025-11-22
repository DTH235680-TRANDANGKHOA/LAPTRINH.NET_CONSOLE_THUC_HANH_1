using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.Write(" Nhap so luong nhan vien: ");
            n = int.Parse(Console.ReadLine());
            Employee[] _arrEmployee = new Employee[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(" Nhap thong tin sinh vien thu: " + (i + 1).ToString());
                _arrEmployee[i] = new Employee();
                _arrEmployee[i].Input();
            }
            Console.WriteLine(" Danh sach hoc sinh: ");
            Console.WriteLine("[ {0,-15}{1,-15}{2,-15}{3,-15} ]", "Id", "Ho Ten", "Nam sinh", "Luong");
            for (int i = 0; i < n; i++)
            {
                _arrEmployee[i].Output();
            }
            Console.ReadLine();
        }
    }
    internal class Employee
    {
        private int _id;
        private string _name;
        private int _yearOfBirth;
        private double _salaryLevel;
        public double basicSalary;

        public Employee()
        {
            _id = 0;
            _name = string.Empty;
            _yearOfBirth = 0;
            _salaryLevel = 0;
            basicSalary = 0;
        }

        // Get Method
        public int GetId
        {
            get { return _id; }
        }

        public string GetName
        {
            get { return _name; }
        }

        public int GetYearOfBirth
        {
            get { return _yearOfBirth; }
        }

        public double GetIncome
        {
            get { return _salaryLevel * basicSalary; }
        }

        // Set method
        public int SetId
        {
            set { _id = value; }
        }

        public string SetName
        {
            set { _name = value; }
        }

        public int SetYearOfBirth
        {
            set { _yearOfBirth = value; }
        }

        public double SetSalaryLevel
        {
            set { _salaryLevel = value; }
        }

        public double SetBasicSalary
        {
            set { basicSalary = value; }
        }

        // Input method
        public void Input()
        {
            double temp = 0;
            Console.Write(" \t -Nhap Id:");
            SetId = Convert.ToInt32(Console.ReadLine());
            Console.Write(" \t -Nhap Ho va Ten:");
            SetName = Console.ReadLine();
            Console.Write(" \t -Nhap Nam sinh:");
            SetYearOfBirth = Convert.ToInt32(Console.ReadLine());
            Console.Write(" \t -Nhap Muc luong:");
            temp = Convert.ToDouble(Console.ReadLine());
            while (temp < 0)
            {
                Console.Write(" \t !!! Muc luong phai lon hon 0");
                temp = Convert.ToDouble(Console.ReadLine());
            }
            SetSalaryLevel = temp;
            Console.Write(" \t -Nhap Luong co ban:");
            temp = Convert.ToDouble(Console.ReadLine());
            while (temp < 0)
            {
                Console.Write(" \t !!! Luong co ban phai lon hon 0");
                temp = Convert.ToDouble(Console.ReadLine());
            }
            SetBasicSalary = temp;
        }

        // Output method
        public void Output()
        {
            Console.WriteLine("[ {0,-15}{1,-15}{2,-15}{3,-15} ]", GetId, GetName, GetYearOfBirth, GetIncome);
        }
    }
}