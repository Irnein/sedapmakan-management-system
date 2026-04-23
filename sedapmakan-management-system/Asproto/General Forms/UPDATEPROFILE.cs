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
using System.Text.RegularExpressions;

namespace Asproto
{
    public partial class UPDATEPROFILE : Form
    {
        private string userId;

        public UPDATEPROFILE(string userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        private void UPDATEPROFILE_Load(object sender, EventArgs e)
        {
            InitData();
        }

        public void InitData()
        {
            ProfileManager manager = new ProfileManager();
            DataTable dt = manager.GetUserInfo(userId);

            
                DataRow row = dt.Rows[0];
                lblFullNameHeader.Text = $"{row["FullName"]}";
                lblUserID.Text = $"{userId}";
                txtFullName.Text = row["FullName"].ToString();
                txtEmail.Text = row["Email"].ToString();
                txtPhoneNumber.Text = row["PhoneNumber"].ToString();
                txtAddress.Text = row["Address"].ToString();

        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhoneNumber.Text.Trim();
            string address = txtAddress.Text.Trim();
            string oldPwd = txtOldPassword.Text.Trim();
            string newPwd = txtNewPassword.Text.Trim();

            var pmFetch = new ProfileManager();
            DataTable dt = pmFetch.GetUserInfo(userId);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("User not found.");
                return;
            }

            DataRow original = dt.Rows[0];

            bool nameChanged = fullName != original["FullName"].ToString();
            bool emailChanged = email != original["Email"].ToString();
            bool phoneChanged = phone != original["PhoneNumber"].ToString();
            bool addressChanged = address != original["Address"].ToString();
            bool pwdChanged = !string.IsNullOrEmpty(newPwd);

            if (!nameChanged && !emailChanged && !phoneChanged && !addressChanged && !pwdChanged)
            {
                MessageBox.Show("No changes to save.");
                return;
            }

            // ✅ Input Validations (only for changed fields)
            if (nameChanged && string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Full name cannot be empty.");
                return;
            }

            if (emailChanged)
            {
                if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                {
                    MessageBox.Show("Invalid email format.");
                    return;
                }
            }

            if (phoneChanged)
            {
                if (string.IsNullOrWhiteSpace(phone) || !IsValidPhone(phone))
                {
                    MessageBox.Show("Phone number must be numeric and between 9 to 15 digits.");
                    return;
                }
            }

            if (addressChanged && string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Address cannot be empty.");
                return;
            }

            if (string.IsNullOrEmpty(oldPwd))
            {
                MessageBox.Show("Please enter your current password to save changes.");
                return;
            }

            string actualPwd = original["Password"].ToString();
            if (oldPwd != actualPwd)
            {
                MessageBox.Show("Current password is incorrect.");
                return;
            }

            // Only update changed fields, ignore the rest
            string fNameParam = nameChanged ? fullName : null;
            string emailParam = emailChanged ? email : null;
            string phoneParam = phoneChanged ? phone : null;
            string addrParam = addressChanged ? address : null;
            string newPwdParam = pwdChanged ? newPwd : null;

            var pmUpdate = new ProfileManager();
            bool success = pmUpdate.UpdateUserInfo(
                userId,
                fNameParam,
                emailParam,
                phoneParam,
                addrParam,
                newPwdParam
            );

            if (success)
            {
                MessageBox.Show("Profile updated successfully.");
                InitData();  // reload updated values and clear password boxes
            }
            else
            {
                MessageBox.Show("Failed to update profile.");
            }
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

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
