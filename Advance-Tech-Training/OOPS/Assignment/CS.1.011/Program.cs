//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Assignment.CS._1._011
//{
//    internal class Program
//    {
//        public class Meter
//        {
//            public string MeterSerial { get; set; }
//            public string Location { get; set; }
//            public int LastReadingKwh { get; set; }

//            public Meter(string MeterSerial, string Location, int LastReadingKwh)
//            {
//                this.MeterSerial = MeterSerial;
//                this.Location = Location;
//                this.LastReadingKwh = LastReadingKwh;
//            }
//            //AddReading(int deltaKwh): adds to LastReadingKwh if deltaKwh > 0, else ignore.
//            public void AddReading(int deltaKwh)
//            {
//                if (deltaKwh > 0)
//                {
//                    int LastReadingKwh = +deltaKwh;
//                }
//            }
//            //Summary(): returns "SERIAL Location: X | Reading: Y".

//            public void Summary()
//            {
//                Console.WriteLine($"{MeterSerial} Location: {Location} | Reading: {LastReadingKwh}");
//            }
//        }
//        static void Main(string[] args)
//        {
//            Meter m1 = new Meter("AP-0001", "Feeder-12", 15230); 
//            Meter m2 = new Meter("AP-0002", "DTR-9", 9800);

//            // Call AddReading with valid and invalid deltas
//            m1.AddReading(500);   // valid - should add
//            m1.AddReading(-100);  // invalid - should ignore
//            m2.AddReading(0);     // invalid - should ignore

//            m1.Summary();
//            m2.Summary();

//        }
//    }
//}
