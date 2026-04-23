using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asproto.Admin_Forms
{
    public partial class ManageUsersForm : Form
    {
        private int selectedUserPK = -1;
        private readonly UserManager userManager = new UserManager();
        public ManageUsersForm()
        {
            InitializeComponent();
        }

        private bool isEditMode = false;
        private User editingUser = null;

        private void txtSearchPhone_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearchPhone.Text.Trim().ToLower();
            List<User> allUsers = userManager.GetAllActiveUsers();
            var filtered = allUsers
                .Where(u => u.PhoneNumber != null && u.PhoneNumber.ToLower().Contains(filter))
                .ToList();

            dgvUsers.DataSource = filtered;
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (selectedUserPK == -1)
            {
                MessageBox.Show("Please select a user to edit.");
                return;
            }

            DataGridViewRow row = dgvUsers.CurrentRow;
            if (row == null)
            {
                MessageBox.Show("Invalid selection.");
                return;
            }

            User selectedUser = new User
            {
                UserPK = selectedUserPK,
                UserID = row.Cells["UserID"].Value?.ToString(),
                FullName = row.Cells["FullName"].Value?.ToString(),
                Email = row.Cells["Email"].Value?.ToString(),
                PhoneNumber = row.Cells["PhoneNumber"].Value?.ToString(),
                Address = row.Cells["Address"].Value?.ToString(),
                Password = row.Cells["Password"].Value?.ToString()
            };

            AddorEditUser editForm = new AddorEditUser(selectedUser);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers(); // Refresh after edit
                selectedUserPK = -1;
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (selectedUserPK == -1)
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                userManager.SoftDeleteUser(selectedUserPK);
                MessageBox.Show("User deleted.");
                LoadUsers();
                selectedUserPK = -1;
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            AddorEditUser addForm = new AddorEditUser();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers(); // Refresh after add
            }
        }

        private void ManageUsersForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }
        private void LoadUsers()
        {
            List<User> users = userManager.GetAllActiveUsers();
            dgvUsers.DataSource = users;
            if (dgvUsers.Columns.Contains("IsDeleted"))
            {
                dgvUsers.Columns["IsDeleted"].Visible = false;
            }
            if (dgvUsers.Columns.Contains("UserPK"))
            {
                dgvUsers.Columns["UserPK"].Visible = false;
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                selectedUserPK = Convert.ToInt32(row.Cells["UserPK"].Value);
                dgvUsers.Rows[e.RowIndex].Selected = true; // Highlight the clicked row
            }
        }
    }
}
