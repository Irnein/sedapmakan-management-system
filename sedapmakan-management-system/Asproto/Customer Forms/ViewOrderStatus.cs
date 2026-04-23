using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asproto
{
    public partial class ViewOrderStatus : Form
    {
        private ViewOrderStatusManager manager = new ViewOrderStatusManager();
        private DataTable allOrders;
        private int customerPK = SessionManager.LoggedInUserPK;
        public ViewOrderStatus()
        {
            InitializeComponent();
        }

        private void btnreqrefund_Click(object sender, EventArgs e)
        {

            if (orderstatdataview.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order.", "Refund Request", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = orderstatdataview.SelectedRows[0];
            int orderId = Convert.ToInt32(selectedRow.Cells["OrderID"].Value);
            string status = selectedRow.Cells["Status"].Value.ToString();

            if (status != "Pending" && status != "In Progress")
            {
                MessageBox.Show("Only Pending or In Progress orders can be refunded.", "Invalid Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (manager.RefundAlreadyRequested(orderId))
            {
                MessageBox.Show("Refund has already been requested for this order.", "Duplicate Request", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string reason = txtReason.Text.Trim();
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Please provide a reason for the refund.", "Missing Reason", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            manager.RequestRefund(orderId, customerPK, reason);
            MessageBox.Show("Refund request submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtReason.Text = string.Empty;

        }

        private void ViewOrderStatus_Load(object sender, EventArgs e)
        {
            cmborderstat.Items.AddRange(new string[] { "All", "Pending", "In Progress", "Completed", "Cancelled" });
            cmborderstat.SelectedIndex = 0;

            LoadOrders();
        }
        private void LoadOrders()
        {
            allOrders = manager.GetCustomerOrders(customerPK);
            orderstatdataview.DataSource = allOrders;

            // Hide the Quantity column
            if (orderstatdataview.Columns.Contains("Quantity"))
            {
                orderstatdataview.Columns["Quantity"].Visible = false;
            }
        }

        private void cmborderstat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (allOrders == null) return;

            string filter = cmborderstat.SelectedItem.ToString();
            if (filter == "All")
            {
                orderstatdataview.DataSource = allOrders;
            }
            else
            {
                var filtered = allOrders.AsEnumerable()
                    .Where(row => row.Field<string>("Status") == filter);

                if (filtered.Any())
                    orderstatdataview.DataSource = filtered.CopyToDataTable();
                else
                    orderstatdataview.DataSource = null;
            }
            if (orderstatdataview.Columns.Contains("Quantity"))
            {
                orderstatdataview.Columns["Quantity"].Visible = false;
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void orderstatdataview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtReason_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
