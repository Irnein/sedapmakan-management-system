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
    public partial class CustomerTopup : Form
    {
        private int customerPK = SessionManager.LoggedInUserPK;
        private EWalletHelper walletHelper = new EWalletHelper();
        public CustomerTopup()
        {
            InitializeComponent();
        }

        private void btnTopUp10_Click(object sender, EventArgs e) => HandleTopUp(10);


        private void btnTopUp20_Click(object sender, EventArgs e) => HandleTopUp(20);


        private void btnTopUp50_Click(object sender, EventArgs e) => HandleTopUp(50);
       

        private void btnTopUp100_Click(object sender, EventArgs e) => HandleTopUp(100);


        private void CustomerTopup_Load(object sender, EventArgs e)
        {
            LoadBalance();
        }
        private void LoadBalance()
        {
            try
            {
                decimal balance = walletHelper.GetBalance(customerPK);
                lblBalance.Text = $"RM{balance:0.00}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load balance: " + ex.Message);
            }
        }

        private void HandleTopUp(decimal amount)
        {
            DialogResult result = MessageBox.Show($"Confirm top-up of RM{amount:0.00}?", "Top Up Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                bool success = walletHelper.TopUp(customerPK, amount);
                if (success)
                {
                    MessageBox.Show($"Successfully topped up RM{amount:0.00}!");
                    LoadBalance();
                }
                else
                {
                    MessageBox.Show("Top-up failed.");
                }
            }
        }

        private void lblBalance_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
