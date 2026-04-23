using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Asproto
{
    public class RefundManager
    {
        // Load all pending refund requests with joined data (User + Refund + Order)
        public DataTable GetPendingRefunds()
        {
            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                string query = @"
                    SELECT 
                        r.RefundID,
                        u.UserID AS CustomerID,
                        u.FullName,
                        o.TotalAmount AS RefundAmount,
                        r.Reason,
                        r.RequestDate
                    FROM RefundRequests r
                    INNER JOIN Users u ON r.CustomerPK = u.UserPK
                    INNER JOIN Orders o ON r.OrderID = o.OrderID
                    WHERE r.Status = 'Pending'";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        public void RejectRefund(int refundId)
        {
            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                string query = "UPDATE RefundRequests SET Status = 'Rejected' WHERE RefundID = @RefundID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RefundID", refundId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Approve refund: updates status + adds money to e-wallet + logs transaction
        public void ApproveRefund(int refundId)
        {
            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Step 1: Get related data (UserPK, Amount, OrderID)
                    string getDetailsQuery = @"
                SELECT u.UserPK, o.TotalAmount, o.OrderID
                FROM RefundRequests r
                INNER JOIN Orders o ON r.OrderID = o.OrderID
                INNER JOIN Users u ON r.CustomerPK = u.UserPK
                WHERE r.RefundID = @RefundID";

                    SqlCommand getCmd = new SqlCommand(getDetailsQuery, conn, transaction);
                    getCmd.Parameters.AddWithValue("@RefundID", refundId);

                    int userPK = 0;
                    int orderId = 0;
                    decimal amount = 0;

                    using (SqlDataReader reader = getCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userPK = Convert.ToInt32(reader["UserPK"]);
                            amount = Convert.ToDecimal(reader["TotalAmount"]);
                            orderId = Convert.ToInt32(reader["OrderID"]);
                        }
                        else
                        {
                            throw new Exception("Refund not found.");
                        }
                    }

                    // Step 2: Update refund status
                    string updateRefundQuery = "UPDATE RefundRequests SET Status = 'Approved' WHERE RefundID = @RefundID";
                    SqlCommand updateCmd = new SqlCommand(updateRefundQuery, conn, transaction);
                    updateCmd.Parameters.AddWithValue("@RefundID", refundId);
                    updateCmd.ExecuteNonQuery();

                    // ✅ Step 3: Update order status to 'Cancelled'
                    string updateOrderQuery = "UPDATE Orders SET Status = 'Cancelled' WHERE OrderID = @OrderID";
                    SqlCommand cancelCmd = new SqlCommand(updateOrderQuery, conn, transaction);
                    cancelCmd.Parameters.AddWithValue("@OrderID", orderId);
                    cancelCmd.ExecuteNonQuery();

                    // Step 4: Add amount back to EWallet
                    string updateWalletQuery = "UPDATE EWallet SET Balance = Balance + @Amount WHERE UserPK = @UserPK";
                    SqlCommand walletCmd = new SqlCommand(updateWalletQuery, conn, transaction);
                    walletCmd.Parameters.AddWithValue("@Amount", amount);
                    walletCmd.Parameters.AddWithValue("@UserPK", userPK);
                    walletCmd.ExecuteNonQuery();

                    // Step 5: Log in EWalletTransactions
                    string insertTxnQuery = @"
                INSERT INTO EWalletTransactions (UserPK, TransactionType, Amount) 
                VALUES (@UserPK, 'Refund', @Amount)";
                    SqlCommand txnCmd = new SqlCommand(insertTxnQuery, conn, transaction);
                    txnCmd.Parameters.AddWithValue("@UserPK", userPK);
                    txnCmd.Parameters.AddWithValue("@Amount", amount);
                    txnCmd.ExecuteNonQuery();

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

    }
















}
