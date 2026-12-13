using System;
using System.Windows.Forms;

namespace Billing_System
{
    public partial class frmReports : Form
    {
        private readonly string searchedCategory;

        public frmReports(string searchedCategory = "")
        {
            InitializeComponent();
            this.searchedCategory = searchedCategory;
        }

        private void btnSearchedReport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(searchedCategory))
            {
                MessageBox.Show("Please search a category in Inventory first!");
                return;
            }

            frmReportView frm = new frmReportView("Searched", searchedCategory);
            frm.Show();
        }

        private void btnSoldProducts_Click(object sender, EventArgs e)
        {
            frmReportView frm = new frmReportView("SoldProducts");
            frm.Show();
        }

        private void btnRemainingStock_Click(object sender, EventArgs e)
        {
            frmReportView frm = new frmReportView("RemainingStock");
            frm.Show();
        }

        private void frmReports_Load(object sender, EventArgs e)
        {

        }
    }
}
