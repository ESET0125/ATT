//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Xml.Linq;
//using static System.Runtime.InteropServices.JavaScript.JSType;

//namespace Assignment.CS._1._012
//{
//    internal class Program
//    {
//        public class Tariff
//        {
//            public string Name;
//            public double RateperKwh;
//            public double FixedCharge;

//            public Tariff(string name)
//            {
//                this.Name = name;
//                RateperKwh = 6.0;
//                FixedCharge = 50.0;
//            }

//            public Tariff(string name, double rate)
//            {
//                this.Name = name;
//                this.RateperKwh = rate;
//                FixedCharge = 50.0;
//            }
//            public Tariff(string name, double rate, double fixedCharge)
//            {
//                this.Name = name;
//                this.RateperKwh = rate;
//                this.FixedCharge = fixedCharge;
//            }

//            public double ComputeBill(double unit)
//            {
//                unit = (unit * RateperKwh) + FixedCharge;
//                return unit;
//            }
//        }
//        static void Main(string[] args)
//        {
//            Tariff t1 = new Tariff("Domestic: ");
//            Tariff t2 = new Tariff("Commercial: ", 9.33);
//            Tariff t3 = new Tariff("Agri: ", 3.41, 0.00);

//            Console.WriteLine($"{ t1.Name}: {t1.ComputeBill(120)}");
//            Console.WriteLine($"{ t2.Name}: {t2.ComputeBill(120)}");
//            Console.WriteLine($"{ t3.Name}: {t3.ComputeBill(120)}");
//        }
//    }
//}
