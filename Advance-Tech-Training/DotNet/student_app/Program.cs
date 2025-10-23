using System.Runtime.InteropServices;

namespace app1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("enter name");
            string name = Console.ReadLine();

            Console.WriteLine("enter roll num");
            int roll = Convert.ToInt32(Console.ReadLine());


            Student s1 = new Student();
            s1.input();
            s1.display();

            //input(marks);
            //display(marks);
        }

        //functions
        static int Total(int[] marks) {
            int  total = (marks[0] + marks[1] + marks[2] + marks[3]);
            return total; 
         
        }
        static int Avg(int[] marks)
        {         
            int avg = Total(marks) / marks.Length;
            return avg;

        }
        
        static Array input() {
            int[] arr = new int[4];
            for (int i = 0; i < 4; i++)
            {   
                Console.WriteLine("enter marks");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            return arr;
        }

        static void display(int[] marks) {
            Console.WriteLine("your total marks is : " + Total(marks));
            Console.WriteLine("your average of marks is: " + Avg(marks));
        }

        //functions end

    }
}
