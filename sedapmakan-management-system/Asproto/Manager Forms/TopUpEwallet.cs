using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace Asproto
{
    public partial class HELPTOPUP : Form
    {
        private EWalletHelper walletHelper = new EWalletHelper();
        public HELPTOPUP()
        {
            InitializeComponent();
        }
        public void InitForm()
        {
            // For now, maybe just clear fields or prepare states
            txtSearchUserID.Clear();
            txtTopUpAmount.Clear();
            lblCustomerName.Text = "";
            lblCurrentBalance.Text = "";
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtSearchUserID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            string userId = txtSearchUserID.Text.Trim();

            if (string.IsNullOrWhiteSpace(userId))
            {
                MessageBox.Show("Please enter a User ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var result = walletHelper.GetCustomerInfo(userId);
                lblCustomerName.Text = result.Name;
                lblCurrentBalance.Text = result.Balance.ToString("C", CultureInfo.GetCultureInfo("ms-MY"));                // Removed lblMessage
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Search Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblCustomerName.Text = "";
                lblCurrentBalance.Text = "";
            }
        }

        private void txtTopUpAmount_TextChanged(object sender, EventArgs e)
        {

        }


   

        private void btnTopUpBalance_Click(object sender, EventArgs e)
        {
            string userId = txtSearchUserID.Text.Trim();
            string amountText = txtTopUpAmount.Text.Trim();

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(amountText))
            {
                MessageBox.Show("Please enter both User ID and top-up amount.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(amountText, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Invalid top-up amount.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                walletHelper.TopUpCustomer(userId, amount);

                // Refresh info after top-up
                var result = walletHelper.GetCustomerInfo(userId);
                lblCustomerName.Text = result.Name;
                lblCurrentBalance.Text = result.Balance.ToString("C", CultureInfo.GetCultureInfo("ms-MY"));

                MessageBox.Show($"Successfully topped up RM {amount}.", "Top-Up Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTopUpAmount.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Top-Up Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTopUpAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g. backspace)
            if (char.IsControl(e.KeyChar))
                return;

            // Allow digits
            if (char.IsDigit(e.KeyChar))
                return;

            // Allow one decimal point
            if (e.KeyChar == '.' && !txtTopUpAmount.Text.Contains("."))
                return;

            // Block everything else
            e.Handled = true;
        }

        private void HELPTOPUP_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
