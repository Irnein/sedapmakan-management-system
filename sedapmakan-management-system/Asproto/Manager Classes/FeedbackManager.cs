using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Asproto
{
    public class Feedback
    {
        public int FeedbackID { get; set; }
        public string UserID { get; set; }  // ✅ Shown in DataGridView
        public string Message { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string Response { get; set; }
        public DateTime? RespondedAt { get; set; }
    }

    public class FeedbackManager
    {
        private string connectionString;

        public FeedbackManager(string conString)
        {
            this.connectionString = conString;
        }

        public List<Feedback> GetAllFeedback(bool onlyUnresponded = false)
        {
            List<Feedback> feedbackList = new List<Feedback>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = @"
            SELECT 
                f.FeedbackID,
                u.UserID,
                f.Message,
                f.SubmittedAt,
                f.Response,
                f.RespondedAt
            FROM Feedback f
            JOIN Users u ON f.CustomerPK = u.UserPK";

                if (onlyUnresponded)
                    query += " WHERE f.Response IS NULL";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    feedbackList.Add(new Feedback
                    {
                        FeedbackID = Convert.ToInt32(reader["FeedbackID"]),
                        UserID = reader["UserID"].ToString(),
                        Message = reader["Message"].ToString(),
                        SubmittedAt = Convert.ToDateTime(reader["SubmittedAt"]),
                        Response = reader["Response"] != DBNull.Value ? reader["Response"].ToString() : null,
                        RespondedAt = reader["RespondedAt"] != DBNull.Value ? (DateTime?)reader["RespondedAt"] : null
                    });
                }
            }

            return feedbackList;
        }

        public bool RespondToFeedback(int feedbackId, string response)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "UPDATE Feedback SET Response = @response, RespondedAt = GETDATE() WHERE FeedbackID = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@response", response);
                cmd.Parameters.AddWithValue("@id", feedbackId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
