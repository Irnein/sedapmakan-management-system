using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asproto.Customer_class
{

    public partial class ManageMenuForm : Form
    {
        public ManageMenuForm()
        {
            InitializeComponent();
        }

        private void ManageMenuForm_Load(object sender, EventArgs e)
        {
            LoadMenuItems();
        }
        private void LoadMenuItems()
        {
            MenuManager manager = new MenuManager();
            List<MenuItemModel> items = manager.GetAvailableMenuItems();

            dgvMenuchef.DataSource = null;
            dgvMenuchef.Rows.Clear();
            dgvMenuchef.Columns.Clear();
            dgvMenuchef.DataSource = items;

            // Hide columns not needed for editing
            if (dgvMenuchef.Columns.Contains("MenuItemID"))
                dgvMenuchef.Columns["MenuItemID"].Visible = false;
            if (dgvMenuchef.Columns.Contains("ImagePath"))
                dgvMenuchef.Columns["ImagePath"].Visible = false;
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var form = new AddOrEditMenuItemForm(); // Add mode
            form.ShowDialog();
            LoadMenuItems(); // Refresh list after adding
        }

        private void btnEditItem_Click(object sender, EventArgs e)
        {
            if (dgvMenuchef.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a menu item to edit.");
                return;
            }

            DataGridViewRow row = dgvMenuchef.SelectedRows[0];

            MenuItemModel selectedItem = new MenuItemModel
            {
                MenuItemID = Convert.ToInt32(row.Cells["MenuItemID"].Value),
                Name = row.Cells["Name"].Value.ToString(),
                Description = row.Cells["Description"].Value.ToString(),
                Category = row.Cells["Category"].Value.ToString(),
                Price = Convert.ToDecimal(row.Cells["Price"].Value),
                Status = row.Cells["Status"].Value.ToString(),
                ImagePath = row.Cells["ImagePath"].Value.ToString()
            };

            var form = new AddOrEditMenuItemForm(selectedItem); // Edit mode
            form.ShowDialog();
            LoadMenuItems(); // Refresh after editing
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvMenuchef.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to delete.");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this menu item?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvMenuchef.SelectedRows[0].Cells["MenuItemID"].Value);
                bool success = new MenuManager().SoftDeleteMenuItem(id);

                MessageBox.Show(success ? "Item deleted successfully." : "Failed to delete item.");
                LoadMenuItems();
            }
        }
    }




}
