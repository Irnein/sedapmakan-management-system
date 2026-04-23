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
    public partial class SendFeedbackForm : Form
    {
        private CustomerFeedbackManager feedbackManager = new CustomerFeedbackManager();
        private int customerPK = SessionManager.LoggedInUserPK;
        public SendFeedbackForm()
        {
            InitializeComponent();
        }

        private void btnSubmitFeedback_Click(object sender, EventArgs e)
        {
            string message = txtFeedbackMessage.Text.Trim();

            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Please enter your feedback.");
                return;
            }

            try
            {
                feedbackManager.SubmitFeedback(customerPK, message);
                MessageBox.Show("Feedback sent successfully!");
                txtFeedbackMessage.Clear();
                LoadFeedbackHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting feedback: " + ex.Message);
            }
        }

        private void SendFeedbackForm_Load(object sender, EventArgs e)
        {
            LoadFeedbackHistory();
        }

        private void LoadFeedbackHistory()
        {
            try
            {
                DataTable feedbackData = feedbackManager.GetCustomerFeedback(customerPK);
                dgvFeedbackHistory.DataSource = feedbackData;

                // Hide FeedbackID column
                if (dgvFeedbackHistory.Columns.Contains("FeedbackID"))
                {
                    dgvFeedbackHistory.Columns["FeedbackID"].Visible = false;
                }

                // Optional visual tweaks
                dgvFeedbackHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvFeedbackHistory.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading feedback: " + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
