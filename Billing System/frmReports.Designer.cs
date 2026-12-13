namespace Billing_System
{
    partial class frmReports
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnSearchedReport = new Button();
            btnSoldProducts = new Button();
            btnRemainingStock = new Button();
            SuspendLayout();
            // 
            // btnSearchedReport
            // 
            btnSearchedReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearchedReport.Location = new Point(55, 62);
            btnSearchedReport.Name = "btnSearchedReport";
            btnSearchedReport.Size = new Size(220, 75);
            btnSearchedReport.TabIndex = 0;
            btnSearchedReport.Text = "Searched Report";
            btnSearchedReport.UseVisualStyleBackColor = true;
            btnSearchedReport.Click += btnSearchedReport_Click;
            // 
            // btnSoldProducts
            // 
            btnSoldProducts.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSoldProducts.Location = new Point(340, 62);
            btnSoldProducts.Name = "btnSoldProducts";
            btnSoldProducts.Size = new Size(220, 75);
            btnSoldProducts.TabIndex = 1;
            btnSoldProducts.Text = "Sold Products Report";
            btnSoldProducts.UseVisualStyleBackColor = true;
            btnSoldProducts.Click += btnSoldProducts_Click;
            // 
            // btnRemainingStock
            // 
            btnRemainingStock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemainingStock.Location = new Point(625, 62);
            btnRemainingStock.Name = "btnRemainingStock";
            btnRemainingStock.Size = new Size(220, 75);
            btnRemainingStock.TabIndex = 2;
            btnRemainingStock.Text = "Remaining Stock Report";
            btnRemainingStock.UseVisualStyleBackColor = true;
            btnRemainingStock.Click += btnRemainingStock_Click;
            // 
            // frmReports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 200);
            Controls.Add(btnRemainingStock);
            Controls.Add(btnSoldProducts);
            Controls.Add(btnSearchedReport);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmReports";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reports";
            Load += frmReports_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnSearchedReport;
        private Button btnSoldProducts;
        private Button btnRemainingStock;
    }
}
