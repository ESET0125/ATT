using System.Diagnostics.Tracing;
using static DependencyInjection.Program;
//using static DependencyInjection.Program.V8Engine;

namespace DependencyInjection
{
    internal class Program
    {

        class Singleton
        {
            private static Singleton obj;

            // private constructor to restricting it from creating object outside the class
            private Singleton() { }

            // return type of this method is my class for creating an object
            public static Singleton getInstance()
            {
                if (obj == null)
                {
                    obj = new Singleton();
                    Console.WriteLine("Object created");
                }
                return obj;
            }
        }
       public static void Main(string[] args)
        {
            Singleton s1 = Singleton.getInstance(); // we are calling the method without creating an object
            Singleton s2 = Singleton.getInstance();
            if (s1 == s2)
            {
                Console.WriteLine("Both the objects are same");
            }
            else
            {
                Console.WriteLine("Objects are different");
            }
       }
        //public interface Engine
        //{
        //    void Start() { }
        //}

        //public class V8Engine : Engine {
        //    public void Start()
        //    {
        //        Console.WriteLine("V8 Engine roaring!");
        //    }
        //}
        //public class ElectricEngine : Engine
        //{
        //    public void Start()
        //    {
        //        Console.WriteLine("Electric Engine humming!");
        //    }
        //}

        //public class Car
        //{
        //    private Engine engine;

        //    // CONSTRUCTOR INJECTION: Car demands an engine upfront
        //    public Car(Engine engine)
        //    {
        //        this.engine = engine;  
        //    }

        //    public void Drive()
        //    {
        //        engine.Start();   
        //    }

        //}

        //static void Main(string[] args)
        //{
        //    // WE choose V8 Engine
        //    var sportsCar = new Car(new V8Engine());
        //    sportsCar.Drive(); 

        //    // WE choose Electric Engine
        //    var ecoCar = new Car(new ElectricEngine());
        //    ecoCar.Drive();    
        //}
    }
}
