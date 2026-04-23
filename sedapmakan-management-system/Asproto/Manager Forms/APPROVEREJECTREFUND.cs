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

namespace Asproto
{
    public partial class APPROVEREJECTREFUND : Form
    {
        private RefundManager refundManager = new RefundManager();
        public APPROVEREJECTREFUND()
        {
            InitializeComponent();

        }
        public void InitData()
        {
            if (dgvRefunds.Columns.Count == 0)
            {
                dgvRefunds.Columns.Add("RefundID", "Refund ID");
                dgvRefunds.Columns.Add("UserID", "Customer ID");
                dgvRefunds.Columns.Add("FullName", "Full Name");
                dgvRefunds.Columns.Add("TotalAmount", "Refund Amount");
                dgvRefunds.Columns.Add("Reason", "Reason");
                dgvRefunds.Columns.Add("Status", "Status");
            }
            dgvRefunds.Rows.Clear();
           

            using (SqlConnection conn = new SqlConnection(DBHelper.ConnectionString))
            {
                string query = @"
                    SELECT rr.RefundID, u.UserID, u.FullName, o.TotalAmount, rr.Reason, rr.Status
                    FROM RefundRequests rr
                    JOIN Users u ON rr.CustomerPK = u.UserPK
                    JOIN Orders o ON rr.OrderID = o.OrderID
                    WHERE rr.Status = 'Pending'";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    dgvRefunds.Rows.Add(
                        reader["RefundID"],
                        reader["UserID"],
                        reader["FullName"],
                        reader["TotalAmount"],
                        reader["Reason"],
                        reader["Status"]
                    );
                }

                conn.Close();
            }

           


        }

        

        private void btnApproveSelected_Click(object sender, EventArgs e)
        {

            if (dgvRefunds.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a refund to approve.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int refundID = Convert.ToInt32(dgvRefunds.SelectedRows[0].Cells["RefundID"].Value);

            try
            {
                refundManager.ApproveRefund(refundID);
                MessageBox.Show($"Refund ID {refundID} approved and amount credited.", "Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                InitData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRejectSelected_Click(object sender, EventArgs e)
        {
            if (dgvRefunds.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a refund to reject.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int refundID = Convert.ToInt32(dgvRefunds.SelectedRows[0].Cells["RefundID"].Value);

            try
            {
                refundManager.RejectRefund(refundID);
                MessageBox.Show($"Refund ID {refundID} rejected.", "Rejected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                InitData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void APPROVEREJECTREFUND_Load(object sender, EventArgs e)
        {

        }

        private void dgvRefunds_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}