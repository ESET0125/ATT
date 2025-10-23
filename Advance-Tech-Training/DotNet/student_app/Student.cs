using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace app1
{
    internal class Student
    {
        public int[] marks = new int[4];
        public int roll;
        public string name;
        public string address;

        public Student()
        {

        }
        public Student(string name, int roll, int[] marks)
        {
            this.roll = roll;
            this.name = name;
            this.marks = marks;
        }

        public Student(int[] marks, int roll, string name, string address)
        {
            this.marks = marks;
            this.roll = roll;
            this.name = name;
            this.address = address;
        }

        public void input()
        {
            int[] arr = new int[4];
            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine("enter marks");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            this.marks = arr;
        }
        public int Total(int[] marks)
        {
            int total = 0;
            for (int i = 0; i < 4; i++)
            {
                total = total + marks[i];
            }   
            return total;

        }
        public int Avg(int[] marks)
        {
            int avg = Total(marks) / marks.Length;
            return avg;

        }
        public void display()
        {
            Console.WriteLine("your total marks is : " + Total(this.marks));
            Console.WriteLine("your average of marks is: " + Avg(this.marks));
        }
    }
}
