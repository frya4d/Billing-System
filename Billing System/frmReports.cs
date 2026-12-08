using System;
using System.Windows.Forms;

namespace Billing_System
{
    public partial class frmReports : Form
    {
        public frmReports()
        {
            InitializeComponent();
        }

        private void btnDailySales_Click(object sender, EventArgs e)
        {
            frmReportView frm = new frmReportView("Daily");
            frm.Show();
        }

        private void btnMonthlySales_Click(object sender, EventArgs e)
        {
            frmReportView frm = new frmReportView("Monthly");
            frm.Show();
        }

        private void btnCustomerWise_Click(object sender, EventArgs e)
        {
            frmReportView frm = new frmReportView("CustomerWise");
            frm.Show();
        }

        private void btnProductWise_Click(object sender, EventArgs e)
        {
            frmReportView frm = new frmReportView("ProductWise");
            frm.Show();
        }

        private void btnOutOfStock_Click(object sender, EventArgs e)
        {
            frmReportView frm = new frmReportView("OutOfStock");
            frm.Show();
        }

        private void btnAllCustomers_Click(object sender, EventArgs e)
        {
            frmReportView frm = new frmReportView("AllCustomers");
            frm.Show();
        }

        private void frmReports_Load(object sender, EventArgs e)
        {

        }
    }
}
