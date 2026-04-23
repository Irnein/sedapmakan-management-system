using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asproto
{
    public class CustomerRegistrationManager
    {
        private readonly string connectionString = DBHelper.ConnectionString;

        public bool RegisterNewCustomer(string fullName, string email, string phone, string address, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Step 1: Generate next UserID (e.g., C0003)
                    string getMaxQuery = "SELECT MAX(UserID) FROM Users WHERE UserID LIKE 'C%'";
                    SqlCommand getMaxCmd = new SqlCommand(getMaxQuery, conn, transaction);
                    object result = getMaxCmd.ExecuteScalar();
                    string newUserID = GenerateNextCustomerID(result?.ToString());

                    // Step 2: Insert into Users
                    string insertUserQuery = @"
                        INSERT INTO Users (UserID, FullName, Email, PhoneNumber, Address, Password)
                        VALUES (@UserID, @FullName, @Email, @PhoneNumber, @Address, @Password);
                        SELECT SCOPE_IDENTITY();";
                    SqlCommand insertUserCmd = new SqlCommand(insertUserQuery, conn, transaction);
                    insertUserCmd.Parameters.AddWithValue("@UserID", newUserID);
                    insertUserCmd.Parameters.AddWithValue("@FullName", fullName);
                    insertUserCmd.Parameters.AddWithValue("@Email", email);
                    insertUserCmd.Parameters.AddWithValue("@PhoneNumber", phone);
                    insertUserCmd.Parameters.AddWithValue("@Address", address);
                    insertUserCmd.Parameters.AddWithValue("@Password", password);

                    int newUserPK = Convert.ToInt32(insertUserCmd.ExecuteScalar());

                    // Step 3: Initialize EWallet
                    string insertWalletQuery = "INSERT INTO EWallet (UserPK, Balance) VALUES (@UserPK, 0.00)";
                    SqlCommand insertWalletCmd = new SqlCommand(insertWalletQuery, conn, transaction);
                    insertWalletCmd.Parameters.AddWithValue("@UserPK", newUserPK);
                    insertWalletCmd.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private string GenerateNextCustomerID(string lastID)
        {
            if (string.IsNullOrEmpty(lastID))
                return "C0001";

            int num = int.Parse(lastID.Substring(1)) + 1;
            return "C" + num.ToString("D4");
        }
        
        
        public bool IsNameAndPasswordTaken(string fullName, string password)
        {
            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE FullName = @FullName AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Password", password);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }
}
