using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Asproto.chef;

namespace Asproto.Customer_class
{
    public partial class ChefPage : Form
    {
        private string chefUserID;

        public ChefPage(string userID)
        {
            InitializeComponent();
            this.chefUserID = userID;
        }

        private void LoadFormIntoPanel(Form form)
        {
            mainPanel.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(form);
            form.Show();
        }
        private void ChefPage_Load(object sender, EventArgs e)
        {

        }

        private void btnMenuManager_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ManageMenuForm());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnvieworders_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ChefViewOrderForm());
        }

        private void btnupdprf_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new UPDATEPROFILE(SessionManager.LoggedInUserID));
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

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

        private void ChefPage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void csidepanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
