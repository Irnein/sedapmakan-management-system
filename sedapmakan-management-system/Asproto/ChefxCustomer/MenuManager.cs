using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asproto
{
    public class MenuManager
    {
        private string _connectionString = DBHelper.ConnectionString;

        public List<MenuItemModel> GetAvailableMenuItems()
        {
            var items = new List<MenuItemModel>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM MenuItems WHERE IsDeleted = 0";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    items.Add(new MenuItemModel
                    {
                        MenuItemID = (int)reader["MenuItemID"],
                        Name = reader["Name"].ToString(),
                        Description = reader["Description"].ToString(),
                        Category = reader["Category"].ToString(),
                        Price = (decimal)reader["Price"],
                        Status = reader["Status"].ToString(),
                        ImagePath = reader["ImagePath"].ToString()
                    });
                }
            }

            return items;
        }

        public string GetMenuItemStatus(string itemName)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT Status FROM MenuItems WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", itemName);

                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "Unavailable";
            }
        }
        public bool AddMenuItem(MenuItemModel item)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"
                INSERT INTO MenuItems (Name, Description, Category, Price, Status, ImagePath)
                VALUES (@Name, @Description, @Category, @Price, @Status, @ImagePath)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@Description", item.Description);
                cmd.Parameters.AddWithValue("@Category", item.Category);
                cmd.Parameters.AddWithValue("@Price", item.Price);
                cmd.Parameters.AddWithValue("@Status", item.Status);
                cmd.Parameters.AddWithValue("@ImagePath", item.ImagePath ?? "");

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool UpdateMenuItem(MenuItemModel item)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"
                UPDATE MenuItems 
                SET Name = @Name, Description = @Description, Category = @Category,
                    Price = @Price, Status = @Status, ImagePath = @ImagePath
                WHERE MenuItemID = @MenuItemID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MenuItemID", item.MenuItemID);
                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@Description", item.Description);
                cmd.Parameters.AddWithValue("@Category", item.Category);
                cmd.Parameters.AddWithValue("@Price", item.Price);
                cmd.Parameters.AddWithValue("@Status", item.Status);
                cmd.Parameters.AddWithValue("@ImagePath", item.ImagePath ?? "");

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Optional: Delete menu item
        public bool SoftDeleteMenuItem(int menuItemID)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "UPDATE MenuItems SET IsDeleted = 1 WHERE MenuItemID = @MenuItemID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MenuItemID", menuItemID);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }

        }

    }
}

