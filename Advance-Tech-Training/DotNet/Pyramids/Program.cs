
using System.Collections.Specialized;

namespace Pyramids
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 5;
            //1st
            for (int i = 1; i <= n; i++)
            {
                for(int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            //2nd
            Console.WriteLine();
            for (int i = n; i >= 1; i--)
            {
                for (int j = 1; j <= i ; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            //3rd
            Console.WriteLine();
            for( int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    int sum = i + j;
                    if(sum < 6)
                    {
                        Console.Write(" ");
                    }
                    else
                    {
                        Console.Write("*");
                    }
                }
                Console.WriteLine();
            }

            //4th
            Console.WriteLine();
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    if(j < i)
                    {
                        Console.Write(" ");
                    }
                    else
                    {
                        Console.Write("*");
                    }
                }
                Console.WriteLine();
            }



        }
    }
}
