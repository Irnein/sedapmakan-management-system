using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Asproto
{
    public class ViewOrderStatusManager
    {
        private string _connectionString = DBHelper.ConnectionString;



        public DataTable GetCustomerOrders(int customerPK)
        {
            DataTable ordersTable = new DataTable();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT 
                        o.OrderID,
                        FORMAT(o.OrderDate, 'yyyy-MM-dd HH:mm') AS OrderDate,
                        mi.Name AS MenuItem,
                        od.Quantity,
                        od.Subtotal,
                        o.Status,
                        ISNULL(u.FullName, 'Not Assigned') AS AssignedChef
                    FROM Orders o
                    INNER JOIN OrderDetails od ON o.OrderID = od.OrderID
                    INNER JOIN MenuItems mi ON od.MenuItemID = mi.MenuItemID
                    LEFT JOIN Users u ON o.ChefPK = u.UserPK
                    WHERE o.CustomerPK = @CustomerPK
                    ORDER BY o.OrderDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerPK", customerPK);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ordersTable);
            }

            return ordersTable;
        }

        public bool RefundAlreadyRequested(int orderId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM RefundRequests WHERE OrderID = @OrderID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderId);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public bool CanRequestRefund(int orderId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Status FROM Orders WHERE OrderID = @OrderID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderId);

                conn.Open();
                string status = cmd.ExecuteScalar()?.ToString();
                return status == "Pending" || status == "In Progress";
            }
        }

        public void RequestRefund(int orderId, int customerPK, string reason = "Customer requested refund")
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO RefundRequests (OrderID, CustomerPK, RequestDate, Status, Reason)
                    VALUES (@OrderID, @CustomerPK, GETDATE(), 'Pending', @Reason)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                cmd.Parameters.AddWithValue("@CustomerPK", customerPK);
                cmd.Parameters.AddWithValue("@Reason", reason);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}