using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Asproto.Admin_Forms;

namespace Asproto.General_Forms
{
    public partial class AdminPage : Form
    {
        private string userId;
        public AdminPage(string userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        private void LoadFormIntoPanel(Form form)
        {
            MainPanel.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            MainPanel.Controls.Add(form);
            form.Show();
        }
        private void AdminPage_Load(object sender, EventArgs e)
        {

        }

        private void btnManageuser_Click(object sender, EventArgs e)
        {

            LoadFormIntoPanel(new ManageUsersForm());
        }

        private void btnSalesReports_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new SalesAnalytics());
        }

        private void btnEwalletTopup_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new E_walletAnalytics());
        }

        private void btnUserProfile_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new UPDATEPROFILE(SessionManager.LoggedInUserID));
        }

        private void btnlgout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                SessionManager.Logout();
                this.Hide();
                new login().Show();
            }
        }

        private void AdminPage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

      

        private void MainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
