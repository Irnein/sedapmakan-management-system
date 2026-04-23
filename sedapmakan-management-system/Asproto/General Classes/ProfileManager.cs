using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Net;

namespace Asproto
{
    public class ProfileManager
    {
        private readonly string _connectionString = DBHelper.ConnectionString;

        
        // Fetches FullName, Email, PhoneNumber, Address, and Password for the given userID.
        
        public DataTable GetUserInfo(string userId)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "SELECT FullName, Email, PhoneNumber, Address, Password FROM Users WHERE UserID = @userId AND IsDeleted = 0", con))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                var adapter = new SqlDataAdapter(cmd);
                var userData = new DataTable();
                adapter.Fill(userData);
                return userData;
            }
        }

       
        // Updates any combination of FullName, Email, PhoneNumber, Address, and Password.
        // Pass null for any field you don’t want to change.
        public bool UpdateUserInfo(
            string userId,
            string fullName,
            string email,
            string phone,
            string address,
            string newPassword = null)
        {
            var updates = new List<string>();
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@UserId", userId)
            };

            if (fullName != null)
            {
                updates.Add("FullName = @FullName");
                parameters.Add(new SqlParameter("@FullName", fullName));
            }
            if (email != null)
            {
                updates.Add("Email = @Email");
                parameters.Add(new SqlParameter("@Email", email));
            }
            if (phone != null)
            {
                updates.Add("PhoneNumber = @Phone");
                parameters.Add(new SqlParameter("@Phone", phone));
            }
            if (address != null)
            {
                updates.Add("Address = @Address");
                parameters.Add(new SqlParameter("@Address", address));
            }
            if (!string.IsNullOrEmpty(newPassword))
            {
                updates.Add("Password = @Password");
                parameters.Add(new SqlParameter("@Password", newPassword));
            }

            // If nothing to update, return false
            if (updates.Count == 0)
                return false;

            string sql = $"UPDATE Users SET {string.Join(", ", updates)} WHERE UserID = @UserId";

            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters.ToArray());
                con.Open();
                int affected = cmd.ExecuteNonQuery();
                return affected > 0;
            }
        }
    }
}