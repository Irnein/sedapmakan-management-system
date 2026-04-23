using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Asproto
{
    public class SalesReportManager
    {
        private readonly string connectionString = DBHelper.ConnectionString;

        public DataTable GetSalesReport(string filterType)
        {
            DataTable resultTable = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                string selectClause = "";
                string groupByClause = "";
                string joins = @"
            FROM Orders O
            JOIN Users U ON O.ChefPK = U.UserPK
            JOIN OrderDetails OD ON O.OrderID = OD.OrderID
            JOIN MenuItems M ON OD.MenuItemID = M.MenuItemID
        ";

                if (filterType == "Year")
                {
                    selectClause = "YEAR(O.OrderDate) AS [Year], U.FullName AS ChefName, SUM(OD.Subtotal) AS TotalSales";
                    groupByClause = "YEAR(O.OrderDate), U.FullName";
                }
                else if (filterType == "Month")
                {
                    selectClause = "MONTH(O.OrderDate) AS [Month], U.FullName AS ChefName, SUM(OD.Subtotal) AS TotalSales";
                    groupByClause = "MONTH(O.OrderDate), U.FullName";
                }
                else if (filterType == "Category")
                {
                    selectClause = @"
        M.Category,
        SUM(OD.Quantity) AS TotalQuantitySold,
        SUM(OD.Subtotal) AS TotalSales";

                    groupByClause = "U.FullName, M.Category";
                }

                cmd.CommandText = $"SELECT {selectClause} {joins} GROUP BY {groupByClause}";

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(resultTable);
            }

            return resultTable;
        }

        public List<string> GetAllCategories()
        {
            List<string> categories = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT Category FROM MenuItems";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    categories.Add(reader["Category"].ToString());
                }
            }
            return categories;
        }
    }
}
