using System.Globalization;
using LogiTrack;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.Data.SqlClient;

namespace LogiTrack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DBConnection dbconnect = new DBConnection();
            SqlConnection connection = dbconnect.connectDB();



            int orderIdToFind = 501;

            

            try
            {
                Console.WriteLine("Connecting to database...");

                using (connection)
                {
                    connection.Open();
                    Console.WriteLine("Database successfully connected!");

                    Console.WriteLine($"\nSearching for Order ID: {orderIdToFind}...");

                    Order foundOrder = OrderManager.GetOrderStatus(connection, orderIdToFind);

                    if (foundOrder != null)
                    {
                        Console.WriteLine("Order found!");
                        foundOrder.DisplayStatus();

                    }
                    else
                    {
                        Console.WriteLine($"\nOrder ID {orderIdToFind} was not found in the database.");
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("FATAL ERROR: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nApplication shutdown complete.");
            }

           

        }

    }
}

   



