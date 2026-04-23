using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asproto
{
    public partial class MenuPage : Form
    {
        private List<MenuItemModel> availableItems = new List<MenuItemModel>();
        public MenuPage()
        {
            InitializeComponent();
        }

     

        private void MenuPage_Load(object sender, EventArgs e)
        {
            listViewMenu.View = View.LargeIcon;
            listViewMenu.LargeImageList = new ImageList();
            listViewMenu.LargeImageList.ImageSize = new Size(100, 100);

            MenuManager manager = new MenuManager();
            availableItems = manager.GetAvailableMenuItems();

            int index = 0;
            foreach (var item in availableItems)
            {
                Image img;
                if (System.IO.File.Exists(item.ImagePath))
                {
                    img = Image.FromFile(item.ImagePath);
                }
                else
                {
                    img = SystemIcons.Question.ToBitmap();
                }

                listViewMenu.LargeImageList.Images.Add(item.MenuItemID.ToString(), img);

                ListViewItem lvi = new ListViewItem(item.Name, item.MenuItemID.ToString())
                {
                    Tag = item
                };
                listViewMenu.Items.Add(lvi);
                index++;
            }

            // Set up DataGridView columns if not already set in designer
            if (dgvOrder.Columns.Count == 0)
            {
                dgvOrder.AllowUserToAddRows = false; // ← Disable blank row
                dgvOrder.Columns.Add("MenuItemID", "MenuItemID");
                dgvOrder.Columns["MenuItemID"].Visible = false;
                dgvOrder.Columns.Add("Name", "Name");
                dgvOrder.Columns.Add("Category", "Category");
                dgvOrder.Columns.Add("Description", "Description");
                dgvOrder.Columns.Add("Price", "Price");
                dgvOrder.Columns.Add("Quantity", "Quantity");
                dgvOrder.Columns.Add("Subtotal", "Subtotal");
            }
          
        }

        private void btnclrorder_Click(object sender, EventArgs e)
        {
            dgvOrder.Rows.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (dgvOrder.CurrentRow != null)
            {
                int qty = Convert.ToInt32(dgvOrder.CurrentRow.Cells["Quantity"].Value);
                decimal price = Convert.ToDecimal(dgvOrder.CurrentRow.Cells["Price"].Value);
                qty++;
                dgvOrder.CurrentRow.Cells["Quantity"].Value = qty;
                dgvOrder.CurrentRow.Cells["Subtotal"].Value = qty * price;
            }
        }

        private void lblavailable_Click(object sender, EventArgs e)
        {

        }

        private void btnconfirmorder_Click(object sender, EventArgs e)
        {
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("Your order is empty.");
                return;
            }

            string userId = SessionManager.LoggedInUserID;
            int customerPK = SessionManager.LoggedInUserPK;

            decimal walletBalance;
            try
            {
                walletBalance = new EWalletHelper().GetBalance(customerPK);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to retrieve wallet balance: " + ex.Message);
                return;
            }

            // Calculate total cost of all items
            decimal totalCost = dgvOrder.Rows.Cast<DataGridViewRow>()
                                    .Where(row => row.Cells["Subtotal"].Value != null)
                                    .Sum(row => Convert.ToDecimal(row.Cells["Subtotal"].Value));

            if (walletBalance < totalCost)
            {
                MessageBox.Show($"Insufficient e-wallet balance.\nRequired: RM{totalCost:0.00}, Available: RM{walletBalance:0.00}");
                return;
            }

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    foreach (DataGridViewRow row in dgvOrder.Rows)
                    {
                        if (row.IsNewRow) continue;

                        int menuItemID = Convert.ToInt32(row.Cells["MenuItemID"].Value);
                        int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal unitPrice = Convert.ToDecimal(row.Cells["Price"].Value);

                        // Double-check availability
                        string status = new MenuManager().GetMenuItemStatus(row.Cells["Name"].Value.ToString());
                        if (status != "Available")
                        {
                            throw new Exception($"Item '{row.Cells["Name"].Value}' is no longer available.");
                        }

                        for (int i = 0; i < qty; i++)
                        {
                            // Insert one order per unit
                            SqlCommand cmdOrder = new SqlCommand(@"
                INSERT INTO Orders (CustomerPK, Status, TotalAmount, ChefPK)
                OUTPUT INSERTED.OrderID
                VALUES (@CustomerPK, 'Pending', @TotalAmount, NULL)", conn, transaction);
                            cmdOrder.Parameters.AddWithValue("@CustomerPK", customerPK);
                            cmdOrder.Parameters.AddWithValue("@TotalAmount", unitPrice);
                            int orderId = (int)cmdOrder.ExecuteScalar();

                            // Insert order detail (1 quantity per order)
                            SqlCommand cmdDetail = new SqlCommand(@"
                INSERT INTO OrderDetails (OrderID, MenuItemID, Quantity, Subtotal)
                VALUES (@OrderID, @MenuItemID, 1, @Subtotal)", conn, transaction);
                            cmdDetail.Parameters.AddWithValue("@OrderID", orderId);
                            cmdDetail.Parameters.AddWithValue("@MenuItemID", menuItemID);
                            cmdDetail.Parameters.AddWithValue("@Subtotal", unitPrice);
                            cmdDetail.ExecuteNonQuery();

                            // Deduct from EWallet
                            SqlCommand cmdWallet = new SqlCommand(@"
                UPDATE EWallet SET Balance = Balance - @Amount
                WHERE UserPK = @UserPK", conn, transaction);
                            cmdWallet.Parameters.AddWithValue("@Amount", unitPrice);
                            cmdWallet.Parameters.AddWithValue("@UserPK", customerPK);
                            cmdWallet.ExecuteNonQuery();

                            // Log the transaction
                            SqlCommand cmdTxn = new SqlCommand(@"
                INSERT INTO EWalletTransactions (UserPK, TransactionType, Amount)
                VALUES (@UserPK, 'Usage', @Amount)", conn, transaction);
                            cmdTxn.Parameters.AddWithValue("@UserPK", customerPK);
                            cmdTxn.Parameters.AddWithValue("@Amount", unitPrice);
                            cmdTxn.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("Order placed!");
                    dgvOrder.Rows.Clear();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Failed to place orders: " + ex.Message);
                }
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewMenu.SelectedItems.Count == 0) return;

            var selectedItem = listViewMenu.SelectedItems[0];
            var item = (MenuItemModel)selectedItem.Tag;

            lblAvailableValue.Text = item.Status;
            lblAvailableValue.ForeColor = item.Status == "Available" ? Color.Green : Color.Red;

            if (item.Status != "Available") return;

            // Check if the item is already in the order grid
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                object cellValue = row.Cells["MenuItemID"].Value;
                if (cellValue != null && (int)cellValue == item.MenuItemID)
                {
                    int qty = Convert.ToInt32(row.Cells["Quantity"].Value) + 1;
                    row.Cells["Quantity"].Value = qty;
                    row.Cells["Subtotal"].Value = qty * Convert.ToDecimal(row.Cells["Price"].Value);
                    return;
                }
            }

            // Add new item row
            dgvOrder.Rows.Add(
                item.MenuItemID,
                item.Name,
                item.Category,
                item.Description,
                item.Price,
                1,
                item.Price
            );
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (dgvOrder.CurrentRow != null)
            {
                int qty = Convert.ToInt32(dgvOrder.CurrentRow.Cells["Quantity"].Value);
                decimal price = Convert.ToDecimal(dgvOrder.CurrentRow.Cells["Price"].Value);
                if (qty > 1)
                {
                    qty--;
                    dgvOrder.CurrentRow.Cells["Quantity"].Value = qty;
                    dgvOrder.CurrentRow.Cells["Subtotal"].Value = qty * price;
                }
                else
                {
                    dgvOrder.Rows.Remove(dgvOrder.CurrentRow);
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
