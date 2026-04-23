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
    public partial class ManagerPage : Form
    {
        private string userId; // Store manager's ID (e.g., "M0001")
        public ManagerPage(string userId)
        {
            InitializeComponent();
            this.userId = userId;
        }
        public void loadform(object Form)
        {
            if (this.Mainpanel.Controls.Count > 0)
                this.Mainpanel.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.Mainpanel.Controls.Add(f);
            this.Mainpanel.Tag = f;
            f.Show();
        }
        private void ManagerPage_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FEEDBACKGEN feedbackForm = new FEEDBACKGEN();
            loadform(feedbackForm);
            feedbackForm.InitData();  
        }


        private void button3_Click(object sender, EventArgs e)
        {
            HELPTOPUP helpTopUpForm = new HELPTOPUP();
            loadform(helpTopUpForm);
            helpTopUpForm.InitForm();  // ⬅️ You’ll define this in HELPTOPUP.cs
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            APPROVEREJECTREFUND refundForm = new APPROVEREJECTREFUND();
            loadform(refundForm);
            refundForm.InitData(); // Load data into DataGridView 
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Pass userId to the update profile form
            UPDATEPROFILE updateProfileForm = new UPDATEPROFILE(userId);
            loadform(updateProfileForm);
            // InitData will be called inside the form's Load event
        }

        private void Mainpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                SessionManager.Logout();
                this.Hide();
                new login().Show();
            }
        }

        private void ManagerPage_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
