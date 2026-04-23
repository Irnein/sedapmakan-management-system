using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Asproto.ManagerXCustomer;

namespace Asproto
{
    public partial class CustomerPage : Form
    {
        public CustomerPage()
        {
            InitializeComponent();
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

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

   
        private void btnshowMenupage_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new MenuPage());
        }

      

        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ViewOrderStatus());
        }

        private void btnsendfeedback_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new SendFeedbackForm());
        }

        private void btnrefundstatus_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new RefundStatus());
        }

        private void btnCheckBalance_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new CustomerTopup());
        }

        private void btnUserProfile_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new UPDATEPROFILE(SessionManager.LoggedInUserID));
        }

        private void csidepanel_Paint(object sender, PaintEventArgs e)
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

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CustomerPage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
