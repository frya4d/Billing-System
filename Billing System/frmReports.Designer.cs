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
            btnDailySales = new Button();
            btnMonthlySales = new Button();
            btnCustomerWise = new Button();
            btnProductWise = new Button();
            btnOutOfStock = new Button();
            btnAllCustomers = new Button();
            SuspendLayout();
            // 
            // btnDailySales
            // 
            btnDailySales.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDailySales.Location = new Point(55, 55);
            btnDailySales.Name = "btnDailySales";
            btnDailySales.Size = new Size(220, 65);
            btnDailySales.TabIndex = 0;
            btnDailySales.Text = "Daily sales report";
            btnDailySales.UseVisualStyleBackColor = true;
            btnDailySales.Click += btnDailySales_Click;
            // 
            // btnMonthlySales
            // 
            btnMonthlySales.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMonthlySales.Location = new Point(340, 55);
            btnMonthlySales.Name = "btnMonthlySales";
            btnMonthlySales.Size = new Size(220, 65);
            btnMonthlySales.TabIndex = 1;
            btnMonthlySales.Text = "Monthly sales report";
            btnMonthlySales.UseVisualStyleBackColor = true;
            btnMonthlySales.Click += btnMonthlySales_Click;
            // 
            // btnCustomerWise
            // 
            btnCustomerWise.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCustomerWise.Location = new Point(625, 55);
            btnCustomerWise.Name = "btnCustomerWise";
            btnCustomerWise.Size = new Size(220, 65);
            btnCustomerWise.TabIndex = 2;
            btnCustomerWise.Text = "Customer-wise Report";
            btnCustomerWise.UseVisualStyleBackColor = true;
            btnCustomerWise.Click += btnCustomerWise_Click;
            // 
            // btnProductWise
            // 
            btnProductWise.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnProductWise.Location = new Point(55, 170);
            btnProductWise.Name = "btnProductWise";
            btnProductWise.Size = new Size(220, 65);
            btnProductWise.TabIndex = 3;
            btnProductWise.Text = "Product-wise Report";
            btnProductWise.UseVisualStyleBackColor = true;
            btnProductWise.Click += btnProductWise_Click;
            // 
            // btnOutOfStock
            // 
            btnOutOfStock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnOutOfStock.Location = new Point(340, 170);
            btnOutOfStock.Name = "btnOutOfStock";
            btnOutOfStock.Size = new Size(220, 65);
            btnOutOfStock.TabIndex = 4;
            btnOutOfStock.Text = "Out-of-Stock Report";
            btnOutOfStock.UseVisualStyleBackColor = true;
            btnOutOfStock.Click += btnOutOfStock_Click;
            // 
            // btnAllCustomers
            // 
            btnAllCustomers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAllCustomers.Location = new Point(625, 170);
            btnAllCustomers.Name = "btnAllCustomers";
            btnAllCustomers.Size = new Size(220, 65);
            btnAllCustomers.TabIndex = 5;
            btnAllCustomers.Text = "Display all customers";
            btnAllCustomers.UseVisualStyleBackColor = true;
            btnAllCustomers.Click += btnAllCustomers_Click;
            // 
            // frmReports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 290);
            Controls.Add(btnAllCustomers);
            Controls.Add(btnOutOfStock);
            Controls.Add(btnProductWise);
            Controls.Add(btnCustomerWise);
            Controls.Add(btnMonthlySales);
            Controls.Add(btnDailySales);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmReports";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reports";
            Load += frmReports_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnDailySales;
        private Button btnMonthlySales;
        private Button btnCustomerWise;
        private Button btnProductWise;
        private Button btnOutOfStock;
        private Button btnAllCustomers;
    }
}
