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
    public partial class CustomerRegisterForm : Form
    {
        public CustomerRegisterForm()
        {
            InitializeComponent();
        }

        private void btnsignup_Click(object sender, EventArgs e)
        {
            string fullName = txtfname.Text.Trim();
            string email = txtemail.Text.Trim();
            string phone = txtpnumber.Text.Trim();
            string address = txtaddress.Text.Trim();
            string password = txtpass.Text;
            string confirmPass = txtconfpass.Text;

            // Basic validations
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPass))
            {
                MessageBox.Show("All fields are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Invalid email format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!phone.All(char.IsDigit) || phone.Length < 9)
            {
                MessageBox.Show("Phone number must be at least 9 digits and numeric.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPass)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if password is already taken
            CustomerRegistrationManager crm = new CustomerRegistrationManager();
            if (crm.IsNameAndPasswordTaken(fullName, password))
            {
                MessageBox.Show("A user with this name already exists. Please choose a diferent name.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool success = crm.RegisterNewCustomer(fullName, email, phone, address, password);

                if (success)
                {
                    MessageBox.Show("Registration successful! Please log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // or navigate back to LoginForm
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
