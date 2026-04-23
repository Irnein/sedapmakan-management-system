using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asproto.chef
{
    public partial class ChefViewOrderForm : Form
    {
        private ChefOrderManager orderManager = new ChefOrderManager();
        private int chefPK = SessionManager.LoggedInUserPK;
        public ChefViewOrderForm()
        {
            InitializeComponent();
        }
        private void LoadOrders()
        {
            try
            {
                DataTable dt = orderManager.GetOrders(chefPK);
                dgvChefOrders.DataSource = dt;

                // Optional: Set column headers if needed
                dgvChefOrders.Columns["OrderID"].Visible = false;
                dgvChefOrders.Columns["CustomerName"].HeaderText = "Customer";
                dgvChefOrders.Columns["MenuItem"].HeaderText = "Item Ordered";
                dgvChefOrders.Columns["Status"].HeaderText = "Order Status";
                dgvChefOrders.Columns["TotalAmount"].HeaderText = "Amount (RM)";
                dgvChefOrders.Columns["OrderDate"].HeaderText = "Date";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
        }
        private void ChefViewOrderForm_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnInprog_Click(object sender, EventArgs e)
        {
            if (dgvChefOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order.");
                return;
            }

            int orderID = Convert.ToInt32(dgvChefOrders.SelectedRows[0].Cells["OrderID"].Value);

            if (orderManager.MarkAsInProgress(orderID, chefPK))
            {
                MessageBox.Show("Order marked as In Progress.");
                LoadOrders();
            }
            else
            {
                MessageBox.Show("Failed to update order. It may already be claimed or in the wrong status.");
            }
        }

        private void btnCompleted_Click(object sender, EventArgs e)
        {
            if (dgvChefOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order.");
                return;
            }

            int orderID = Convert.ToInt32(dgvChefOrders.SelectedRows[0].Cells["OrderID"].Value);

            if (orderManager.MarkAsCompleted(orderID, chefPK))
            {
                MessageBox.Show("Order marked as Completed.");
                LoadOrders();
            }
            else
            {
                MessageBox.Show("Failed to complete order. Only orders assigned to you and in progress can be completed.");
            }
        }
    }
}
