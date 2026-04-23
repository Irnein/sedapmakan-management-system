using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asproto.Admin_Forms
{
    public partial class AddorEditUser : Form
    {
        private UserManager userManager = new UserManager();
        private User userToEdit; // Will be null if adding
        private bool isEditMode;
        public AddorEditUser(User user = null)
        {
            InitializeComponent();
            userToEdit = user;
            isEditMode = user != null;
        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddorEditUser_Load(object sender, EventArgs e)
        {
            cmbRole.Items.AddRange(new string[] { "Admin", "Manager", "Chef", "Customer" });

            if (isEditMode)
            {
                // EDIT MODE
                txtFullName.Text = userToEdit.FullName;
                txtEmail.Text = userToEdit.Email;
                txtPhone.Text = userToEdit.PhoneNumber;
                txtAddress.Text = userToEdit.Address;
                txtPassword.Text = userToEdit.Password;
                string prefix = userToEdit.UserID.Substring(0, 1);
                string roleName = "";

                switch (prefix)
                {
                    case "A":
                        roleName = "Admin";
                        break;
                    case "M":
                        roleName = "Manager";
                        break;
                    case "H":
                        roleName = "Chef";
                        break;
                    case "C":
                        roleName = "Customer";
                        break;
                }

                cmbRole.SelectedItem = roleName;

                cmbRole.Enabled = false; // 🔒 Prevent changing role
                cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbRole.Visible = false;
                lblRole.Visible = false;
            }
        }
        private string GenerateUserID(string role)
        {
            Random rnd = new Random();
            int number = rnd.Next(1000, 9999);
            return role + number;
        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Step 1: Required field check
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || (!isEditMode && cmbRole.SelectedIndex == -1))
            {
                MessageBox.Show("Full name and role are required.");
                return;
            }

            // Step 2: Format validation
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show("Please enter a valid phone number.");
                return;
            }

            // Step 3: Add or Edit
            if (userToEdit == null)
            {
                // ADD MODE
                string roleName = cmbRole.SelectedItem.ToString();
                string rolePrefix = "";

                switch (roleName)
                {
                    case "Admin":
                        rolePrefix = "A";
                        break;
                    case "Manager":
                        rolePrefix = "M";
                        break;
                    case "Chef":
                        rolePrefix = "H";
                        break;
                    case "Customer":
                        rolePrefix = "C";
                        break;
                }

                string newUserID = GenerateUserID(rolePrefix);

                User newUser = new User
                {
                    UserID = newUserID,
                    FullName = txtFullName.Text.Trim(),
                    Email = email,
                    PhoneNumber = phone,
                    Address = txtAddress.Text.Trim(),
                    Password = txtPassword.Text.Trim()
                };

                userManager.AddUser(newUser);
                MessageBox.Show("User added successfully.");
            }
            else
            {
                // EDIT MODE
                userToEdit.FullName = txtFullName.Text.Trim();
                userToEdit.Email = email;
                userToEdit.PhoneNumber = phone;
                userToEdit.Address = txtAddress.Text.Trim();
                userToEdit.Password = txtPassword.Text.Trim();

                userManager.UpdateUser(userToEdit);
                MessageBox.Show("User updated successfully.");
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, pattern);
            }
            catch
            {
                return false;
            }

        }

        private bool IsValidPhone(string phone)
        {
            return phone.All(char.IsDigit) && phone.Length >= 9 && phone.Length <= 15;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
