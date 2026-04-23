using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asproto.ManagerXCustomer
{
    public partial class RefundStatus : Form
    {
        private RefundStatusManager manager = new RefundStatusManager();
        private DataTable allRefunds;
        public RefundStatus()
        {
            InitializeComponent();
        }

        private void RefundStatus_Load(object sender, EventArgs e)
        {
            cmbrefundstatus.Items.AddRange(new string[] { "All", "Pending", "Approved", "Rejected" });
            cmbrefundstatus.SelectedIndex = 0;

            LoadRefunds();
        }

        private void LoadRefunds()
        {
            int customerPK = SessionManager.LoggedInUserPK;
            allRefunds = manager.GetRefundStatusForCustomer(customerPK);
            refunddataview.DataSource = allRefunds;
            refunddataview.Columns["RefundID"].Visible = false;
        }

        private void cmbrefundstatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (allRefunds == null) return;

            string filter = cmbrefundstatus.SelectedItem.ToString();
            if (filter == "All")
            {
                refunddataview.DataSource = allRefunds;
            }
            else
            {
                var filtered = allRefunds.AsEnumerable()
                    .Where(row => row.Field<string>("Status") == filter);

                refunddataview.DataSource = filtered.Any() ? filtered.CopyToDataTable() : null;
            }
        }

        private void cmbrefundstatus_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void refunddataview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
