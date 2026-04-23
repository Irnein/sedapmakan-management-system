using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asproto
{
    public class CustomerFeedbackManager
    {
        private string _connectionString = DBHelper.ConnectionString;

        public void SubmitFeedback(int customerPK, string message)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO Feedback (CustomerPK, Message, SubmittedAt)
                    VALUES (@CustomerPK, @Message, GETDATE())";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerPK", customerPK);
                cmd.Parameters.AddWithValue("@Message", message);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetCustomerFeedback(int customerPK)
        {
            DataTable feedbackTable = new DataTable();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT FeedbackID, Message, SubmittedAt, Response, RespondedAt
                    FROM Feedback
                    WHERE CustomerPK = @CustomerPK
                    ORDER BY SubmittedAt DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerPK", customerPK);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(feedbackTable);
            }

            return feedbackTable;
        }
    }
}