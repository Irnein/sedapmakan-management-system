using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asproto.Admin_Forms
{
    public partial class SalesAnalytics : Form
    {
        SalesReportManager reportManager = new SalesReportManager();
        public SalesAnalytics()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string filterType = cmbFilterType.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(filterType))
            {
                MessageBox.Show("Please select a filter type.");
                return;
            }

            DataTable table = reportManager.GetSalesReport(filterType);
            dgvSalesReport.DataSource = table;

            // Apply custom column headers for Category filter
            if (filterType == "Category")
            {
                
                dgvSalesReport.Columns["Category"].HeaderText = "Category";
                dgvSalesReport.Columns["TotalQuantitySold"].HeaderText = "Quantity Sold";
                dgvSalesReport.Columns["TotalSales"].HeaderText = "Total Sales (RM)";
            }

        }

        private void SalesAnalytics_Load(object sender, EventArgs e)
        {
            cmbFilterType.Items.Clear();
            cmbFilterType.Items.AddRange(new string[] { "Year", "Month", "Category" });
            cmbFilterType.SelectedIndex = -1; // Make sure nothing is pre-selected
        }
    }
}
