using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Asproto.Customer_class;

namespace Asproto
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
            this.AcceptButton = button1;
        }

        public string conString = DBHelper.ConnectionString;

       
        private void button1_Click(object sender, EventArgs e)
        {
            string conString = DBHelper.ConnectionString;
            using (SqlConnection con = new SqlConnection(conString))
            {
                try
                {
                    con.Open();
                    string enteredName = Userbox.Text.Trim();
                    string enteredPassword = Passbox.Text.Trim();

                    string query = @"SELECT UserPK, FullName, UserID FROM Users WHERE FullName COLLATE SQL_Latin1_General_CP1_CS_AS = @name AND Password COLLATE SQL_Latin1_General_CP1_CS_AS = @password 
                    AND IsDeleted = 0";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", enteredName);
                        cmd.Parameters.AddWithValue("@password", enteredPassword);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                SessionManager.LoggedInUserPK = Convert.ToInt32(reader["UserPK"]);
                                string userID = reader["UserID"].ToString();
                                string roleLetter = userID.Substring(0, 1).ToUpper();
                                SessionManager.LoggedInUserID = userID;

                                switch (roleLetter)
                                {
                                    case "A":
                                        MessageBox.Show("Login successful! Welcome Admin.");
                                        this.Hide();
                                        General_Forms.AdminPage adminForm = new General_Forms.AdminPage(userID);
                                        adminForm.Show();
                                        break;

                                    case "M":
                                        MessageBox.Show("Login successful! Welcome Manager.");
                                        this.Hide();
                                        ManagerPage managerForm = new ManagerPage(userID);
                                        managerForm.Show(); // no need to call this.Hide() again
                                        break;

                                    case "C":
                                        MessageBox.Show("Login successful! Welcome Customer.");
                                        this.Hide();
                                        CustomerPage customerForm = new CustomerPage();
                                        customerForm.Show();
                                        break;

                                    case "H":
                                        MessageBox.Show("Login successful! Welcome Chef.");
                                        this.Hide();
                                        ChefPage chefForm = new ChefPage(userID);
                                        chefForm.Show();
                                        break;

                                    default:
                                        MessageBox.Show("Login successful, but role is unknown.");
                                        break;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }





















        private void Form1_Load(object sender, EventArgs e)
        {
            this.FormClosed += (s, args) => Application.Exit();
        }

        private void Passbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lb2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide(); 

            CustomerRegisterForm customerregister = new CustomerRegisterForm();
            customerregister.ShowDialog(); // Show registration as a modal dialog

            this.Show(); // Show the login form again after sign-up form is closed
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
