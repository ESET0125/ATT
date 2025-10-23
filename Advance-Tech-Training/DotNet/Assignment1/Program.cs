
// create a class rectangle and add area of 2 reactangle and display it
using System.Formats.Asn1;
using System.Runtime.CompilerServices;

namespace Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("enter dimension of rectanngle 1");
            rectangle r1 = new rectangle();
            r1.input();

            Console.WriteLine("enter dimension of rectanngle 2");
            rectangle r2 = new rectangle();
            r2.input();

            // Console.WriteLine("sum of area of r1 and r2 is: " + sum(r1, r2));
            int r = r1 + r2;

            Console.WriteLine(r);

        }

        public sealed class rectangle
        {
            public int length;
            public int breadth;

            public rectangle()
            {
            }
            public rectangle(int l, int b)
            {
                this.length = l;
                this.breadth = b;
            }
            public void input()

            {
                this.length = Convert.ToInt32(Console.ReadLine());

                this.breadth = Convert.ToInt32(Console.ReadLine());

            }

            public int area()
            {
                return this.length * this.breadth;
            }

            //operator overloading
            public static int operator +(rectangle a, rectangle b)
            {

                return a.area() + b.area();
            }
            public static int sum(rectangle a, rectangle b)
            {
                return (a.area() + b.area());
            }

        }
    }
}
