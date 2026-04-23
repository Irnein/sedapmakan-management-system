using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asproto.chef
{
    public class ChefOrderManager
    {
        private string _connectionString = DBHelper.ConnectionString;

        // Fetch orders for a specific chef
        public DataTable GetOrders(int chefPK)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT 
                O.OrderID, 
                U.FullName AS CustomerName, 
                O.Status, 
                O.TotalAmount, 
                O.OrderDate,
                M.Name AS MenuItem
            FROM Orders O
            JOIN Users U ON O.CustomerPK = U.UserPK
            JOIN OrderDetails OD ON O.OrderID = OD.OrderID
            JOIN MenuItems M ON OD.MenuItemID = M.MenuItemID
            WHERE 
                O.Status = 'Pending'
                OR (O.Status = 'In Progress' AND O.ChefPK = @ChefPK)
        ";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ChefPK", chefPK);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Change status from Pending to In Progress and assign the chef
        public bool MarkAsInProgress(int orderID, int chefPK)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE Orders
                    SET Status = 'In Progress', ChefPK = @ChefPK
                    WHERE OrderID = @OrderID AND Status = 'Pending'";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ChefPK", chefPK);
                cmd.Parameters.AddWithValue("@OrderID", orderID);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Change status from In Progress to Completed (only if assigned to that chef)
        public bool MarkAsCompleted(int orderID, int chefPK)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE Orders
                    SET Status = 'Completed'
                    WHERE OrderID = @OrderID AND Status = 'In Progress' AND ChefPK = @ChefPK";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                cmd.Parameters.AddWithValue("@ChefPK", chefPK);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}