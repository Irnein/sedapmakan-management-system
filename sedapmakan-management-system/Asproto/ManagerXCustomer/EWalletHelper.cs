using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Asproto
{
    public class EWalletHelper
    {

        public (string Name, decimal Balance) GetCustomerInfo(string userId)
        {
            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                string query = @"
    SELECT u.FullName, w.Balance 
    FROM Users u
    INNER JOIN EWallet w ON u.UserPK = w.UserPK 
    WHERE u.UserID = @UserID AND u.UserID LIKE 'C%' AND u.IsDeleted = 0";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string name = reader["FullName"].ToString();
                            decimal balance = Convert.ToDecimal(reader["Balance"]);
                            return (name, balance);
                        }
                        else
                        {
                            throw new Exception("Customer not found.");
                        }
                    }
                }
            }
        }


        public void TopUpCustomer(string userId, decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than 0.");

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();

                // Begin a transaction
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Get the UserPK based on UserID
                        string getUserPkQuery = @"SELECT UserPK FROM Users WHERE UserID = @UserID AND UserID LIKE 'C%' AND IsDeleted = 0";
                        SqlCommand getUserPkCmd = new SqlCommand(getUserPkQuery, conn, transaction);
                        getUserPkCmd.Parameters.AddWithValue("@UserID", userId);

                        object userPkObj = getUserPkCmd.ExecuteScalar();
                        if (userPkObj == null)
                            throw new Exception("Customer not found.");

                        int userPk = Convert.ToInt32(userPkObj);

                        // 2. Top up the balance
                        string topUpQuery = @"
                    UPDATE EWallet 
                    SET Balance = Balance + @Amount 
                    WHERE UserPK = @UserPK";
                        SqlCommand topUpCmd = new SqlCommand(topUpQuery, conn, transaction);
                        topUpCmd.Parameters.AddWithValue("@Amount", amount);
                        topUpCmd.Parameters.AddWithValue("@UserPK", userPk);

                        int rowsAffected = topUpCmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                            throw new Exception("Top-up failed.");

                        // 3. Insert into EWalletTransactions
                        string insertTransactionQuery = @"
                    INSERT INTO EWalletTransactions (UserPK, TransactionType, Amount) 
                    VALUES (@UserPK, 'TopUp', @Amount)";
                        SqlCommand insertCmd = new SqlCommand(insertTransactionQuery, conn, transaction);
                        insertCmd.Parameters.AddWithValue("@UserPK", userPk);
                        insertCmd.Parameters.AddWithValue("@Amount", amount);

                        insertCmd.ExecuteNonQuery();

                        // Commit everything
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw; // Re-throw the error to be caught in the UI
                    }
                }
            }
        }
        public decimal GetBalance(int userpk)
        {
            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                string query = "SELECT Balance FROM EWallet WHERE UserPK = @UserPK";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserPK", userpk);

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    return Convert.ToDecimal(result);
                else
                    throw new Exception("E-wallet balance not found.");
            }
        }
        public bool TopUp(int userPK, decimal amount)
        {
            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();
                SqlTransaction txn = conn.BeginTransaction();
                try
                {
                    var cmd = new SqlCommand("UPDATE EWallet SET Balance = Balance + @Amount WHERE UserPK = @UserPK", conn, txn);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@UserPK", userPK);
                    cmd.ExecuteNonQuery();

                    var cmdLog = new SqlCommand(@"
                INSERT INTO EWalletTransactions (UserPK, TransactionType, Amount)
                VALUES (@UserPK, 'TopUp', @Amount)", conn, txn);
                    cmdLog.Parameters.AddWithValue("@UserPK", userPK);
                    cmdLog.Parameters.AddWithValue("@Amount", amount);
                    cmdLog.ExecuteNonQuery();

                    txn.Commit();
                    return true;
                }
                catch
                {
                    txn.Rollback();
                    return false;
                }
            }
        }
    }
}
