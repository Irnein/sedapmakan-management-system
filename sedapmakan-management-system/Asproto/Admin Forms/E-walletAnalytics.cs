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
    public partial class E_walletAnalytics : Form
    {
        private EWalletReportManager reportManager = new EWalletReportManager();
        private Dictionary<string, int> customerMap = new Dictionary<string, int>();
        public E_walletAnalytics()
        {
            InitializeComponent();
            btnViewAll.Click += new EventHandler(btnViewAll_Click);
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbYear_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btngenreport_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedItem == null || cmbMonth.SelectedItem == null || cmbYear.SelectedItem == null)
            {
                MessageBox.Show("Please select customer, month, and year.");
                return;
            }

            string selectedCustomer = cmbCustomer.SelectedItem.ToString();
            int userPK = customerMap[selectedCustomer];
            int month = int.Parse(cmbMonth.SelectedItem.ToString());
            int year = int.Parse(cmbYear.SelectedItem.ToString());

            DataTable table = reportManager.GetTransactionReport(userPK, year, month);
            dgvEwalletReport.DataSource = table;

            if (table.Rows.Count == 0)
            {
                MessageBox.Show("No transactions found for the selected filters.");
            }
        }

        private void E_walletAnalytics_Load(object sender, EventArgs e)
        {
            // Populate customer ComboBox
            var customers = reportManager.GetAllCustomers();
            foreach (var customer in customers)
            {
                cmbCustomer.Items.Add(customer.FullName);
                customerMap[customer.FullName] = customer.UserPK;
            }

            // Populate month (1 to 12)
            for (int i = 1; i <= 12; i++)
                cmbMonth.Items.Add(i.ToString());

            // Populate year
            var years = reportManager.GetTransactionYears();
            foreach (var y in years)
            {
                cmbYear.Items.Add(y.ToString());
            }

            // Set default index
            if (cmbCustomer.Items.Count > 0) cmbCustomer.SelectedIndex = -1;
            cmbMonth.SelectedIndex = -1;
            cmbYear.SelectedIndex = -1;
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            DataTable table = reportManager.GetAllTransactions();
            dgvEwalletReport.DataSource = table;

            if (table.Rows.Count == 0)
            {
                MessageBox.Show("No transactions found.");
            }
        }
    }
}
