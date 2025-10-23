using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace LogiTrack
{
    public class OrderManager
    {
        private const string OrderTableName = "Orders";

        public static order GetOrderStatus(SqlConnection connection, int targetOrderId)
        {
            order fetchedOrder = null;
            string sqlQuery = $"SELECT order_id, customer_id, order_status FROM {OrderTableName} WHERE order_id = @OrderID";

            using (SqlCommand command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@OrderID", targetOrderId);
            }
            return fetchedOrder;
        }
    }
}
