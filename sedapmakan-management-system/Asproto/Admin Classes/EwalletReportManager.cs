using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Asproto
{
    public class EWalletReportManager
    {
        private readonly string connectionString = DBHelper.ConnectionString;

        // 1. Load customer names (UserPK + FullName)
        public List<(int UserPK, string FullName)> GetAllCustomers()
        {
            var customers = new List<(int, string)>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT UserPK, FullName FROM Users WHERE UserID LIKE 'C%'";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    customers.Add((
                        Convert.ToInt32(reader["UserPK"]),
                        reader["FullName"].ToString()
                    ));
                }
            }

            return customers;
        }

        // 2. Get filtered top-up and usage report
        public DataTable GetTransactionReport(int userPK, int year, int month)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 
                        ET.TransactionDate,
                        U.FullName AS Customer,
                        ET.TransactionType,
                        ET.Amount
                    FROM EWalletTransactions ET
                    JOIN Users U ON ET.UserPK = U.UserPK
                    WHERE ET.UserPK = @UserPK
                    AND YEAR(ET.TransactionDate) = @Year
                    AND MONTH(ET.TransactionDate) = @Month
                    ORDER BY ET.TransactionDate ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserPK", userPK);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Month", month);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }

            return dt;
        }
        public DataTable GetAllTransactions()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            SELECT 
                ET.TransactionDate,
                U.FullName AS Customer,
                ET.TransactionType,
                ET.Amount
            FROM EWalletTransactions ET
            JOIN Users U ON ET.UserPK = U.UserPK
            ORDER BY ET.TransactionDate ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);
            }

            return dt;
        }
        public List<int> GetTransactionYears()
        {
            var years = new List<int>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT YEAR(TransactionDate) AS Year FROM EWalletTransactions ORDER BY Year";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    years.Add(Convert.ToInt32(reader["Year"]));
                }
            }
            return years;
        }
    }
}
