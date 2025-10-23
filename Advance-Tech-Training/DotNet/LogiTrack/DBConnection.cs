using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogiTrack
























































    .
{
    public class DBConnection
    {
        private readonly string _connectionString;
        public DBConnection()
        {
            // This part is correctly setting the catalog to 'LogiTrack'
            _connectionString = @"Data Source=" + @"LAPTOP-U3DH8SKF\SQLEXPRESS" +
                                 ";Initial Catalog=" + "LogiTrack" +
                                 ";Integrated Security=True;" +
                                 "Encrypt=True;" +
                                 "TrustServerCertificate=True;";
        }
        

        public SqlConnection connectDB()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
