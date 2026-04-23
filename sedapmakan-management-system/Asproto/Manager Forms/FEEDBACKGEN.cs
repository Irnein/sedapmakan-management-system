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
    public partial class FEEDBACKGEN : Form
    {
        private FeedbackManager fbManager;
        private int selectedFeedbackID = -1;
        public FEEDBACKGEN()
        {
            InitializeComponent();
            fbManager = new FeedbackManager(DBHelper.ConnectionString);
            dataGridView1.AutoGenerateColumns = true;
        }

        public void InitData()
        {
            
            LoadNewFeedback();
        }

        private void LoadNewFeedback()
        {
            List<Feedback> newFeedbackList = fbManager.GetAllFeedback(true);

            

            if (newFeedbackList.Count == 0)
            {
                MessageBox.Show("Feedback list is empty!");
                return;
            }

            
            dataGridView1.DataSource = newFeedbackList;

            if (dataGridView1.DataSource != null)
            {
                if (dataGridView1.Columns.Contains("FeedbackID"))
                    dataGridView1.Columns["FeedbackID"].Visible = false;

                if (dataGridView1.Columns.Contains("Response"))
                    dataGridView1.Columns["Response"].Visible = false;

                if (dataGridView1.Columns.Contains("RespondedAt"))
                    dataGridView1.Columns["RespondedAt"].Visible = false;
            }
            dataGridView1.ClearSelection();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];
                selectedFeedbackID = Convert.ToInt32(selectedRow.Cells["FeedbackID"].Value);
                string message = selectedRow.Cells["Message"].Value.ToString();

                // Optional: Show selected message in a MessageBox or read-only textbox
                MessageBox.Show("Selected Feedback:\n" + message, "Feedback Details");
            }
        }

        private void btnsubmitResponse_Click(object sender, EventArgs e)
        {
            string response = txtResponse.Text.Trim();

            if (selectedFeedbackID == -1)
            {
                MessageBox.Show("Please select a feedback entry first.");
                return;
            }

            if (string.IsNullOrEmpty(response))
            {
                MessageBox.Show("Please enter a response.");
                return;
            }

            bool success = fbManager.RespondToFeedback(selectedFeedbackID, response);
            if (success)
            {
                MessageBox.Show("Response submitted.");
                txtResponse.Clear();
                selectedFeedbackID = -1;
                LoadNewFeedback(); // Refresh
            }
            else
            {
                MessageBox.Show("Failed to submit response.");
            }
        }
    }
}
