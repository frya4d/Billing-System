namespace Billing_System
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label titleLabel;

        private System.Windows.Forms.GroupBox dateGroupBox;
        private System.Windows.Forms.Label fromLabel;
        private System.Windows.Forms.Label toLabel;
        private System.Windows.Forms.DateTimePicker fromDatePicker;
        private System.Windows.Forms.DateTimePicker toDatePicker;
        private System.Windows.Forms.Button dateReportButton;

        private System.Windows.Forms.GroupBox monthGroupBox;
        private System.Windows.Forms.ComboBox monthComboBox;
        private System.Windows.Forms.NumericUpDown yearNumeric;
        private System.Windows.Forms.Button monthReportButton;

        private System.Windows.Forms.GroupBox categoryGroupBox;
        private System.Windows.Forms.ComboBox categoryComboBox;
        private System.Windows.Forms.Button categoryReportButton;

        private System.Windows.Forms.GroupBox productGroupBox;
        private System.Windows.Forms.TextBox productNameTextBox;
        private System.Windows.Forms.Button productReportButton;

        private System.Windows.Forms.GroupBox customerGroupBox;
        private System.Windows.Forms.ComboBox customerComboBox;
        private System.Windows.Forms.Button customerReportButton;

        private System.Windows.Forms.Button categoryCountButton;
        private System.Windows.Forms.Button currentMonthPurchasesButton;
        private System.Windows.Forms.Button supplierCostButton;
        private System.Windows.Forms.Button purchaseReportButton;

        private System.Windows.Forms.Button currentMonthSalesButton;
        private System.Windows.Forms.Button exportExcelButton;
        private System.Windows.Forms.Button exportPdfButton;

        private System.Windows.Forms.DataGridView reportDataGridView;
        private System.Windows.Forms.Label resultLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            titleLabel = new Label();
            dateGroupBox = new GroupBox();
            fromLabel = new Label();
            fromDatePicker = new DateTimePicker();
            toLabel = new Label();
            toDatePicker = new DateTimePicker();
            dateReportButton = new Button();
            monthGroupBox = new GroupBox();
            monthComboBox = new ComboBox();
            yearNumeric = new NumericUpDown();
            monthReportButton = new Button();
            categoryGroupBox = new GroupBox();
            categoryComboBox = new ComboBox();
            categoryReportButton = new Button();
            productGroupBox = new GroupBox();
            productNameTextBox = new TextBox();
            productReportButton = new Button();
            customerGroupBox = new GroupBox();
            customerComboBox = new ComboBox();
            customerReportButton = new Button();
            categoryCountButton = new Button();
            currentMonthPurchasesButton = new Button();
            supplierCostButton = new Button();
            purchaseReportButton = new Button();
            currentMonthSalesButton = new Button();
            exportExcelButton = new Button();
            exportPdfButton = new Button();
            reportDataGridView = new DataGridView();
            resultLabel = new Label();
            dateGroupBox.SuspendLayout();
            monthGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)yearNumeric).BeginInit();
            categoryGroupBox.SuspendLayout();
            productGroupBox.SuspendLayout();
            customerGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)reportDataGridView).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            titleLabel.Location = new Point(21, 14);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(223, 40);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Reports Center";
            // 
            // dateGroupBox
            // 
            dateGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dateGroupBox.Controls.Add(fromLabel);
            dateGroupBox.Controls.Add(fromDatePicker);
            dateGroupBox.Controls.Add(toLabel);
            dateGroupBox.Controls.Add(toDatePicker);
            dateGroupBox.Controls.Add(dateReportButton);
            dateGroupBox.Location = new Point(27, 62);
            dateGroupBox.Margin = new Padding(3, 4, 3, 4);
            dateGroupBox.Name = "dateGroupBox";
            dateGroupBox.Padding = new Padding(3, 4, 3, 4);
            dateGroupBox.Size = new Size(1029, 72);
            dateGroupBox.TabIndex = 1;
            dateGroupBox.TabStop = false;
            dateGroupBox.Text = "Report depend on specific date:";
            // 
            // fromLabel
            // 
            fromLabel.AutoSize = true;
            fromLabel.Location = new Point(17, 32);
            fromLabel.Name = "fromLabel";
            fromLabel.Size = new Size(46, 20);
            fromLabel.TabIndex = 0;
            fromLabel.Text = "From:";
            // 
            // fromDatePicker
            // 
            fromDatePicker.Format = DateTimePickerFormat.Short;
            fromDatePicker.Location = new Point(80, 28);
            fromDatePicker.Margin = new Padding(3, 4, 3, 4);
            fromDatePicker.Name = "fromDatePicker";
            fromDatePicker.Size = new Size(194, 27);
            fromDatePicker.TabIndex = 1;
            // 
            // toLabel
            // 
            toLabel.AutoSize = true;
            toLabel.Location = new Point(297, 32);
            toLabel.Name = "toLabel";
            toLabel.Size = new Size(28, 20);
            toLabel.TabIndex = 2;
            toLabel.Text = "To:";
            // 
            // toDatePicker
            // 
            toDatePicker.Format = DateTimePickerFormat.Short;
            toDatePicker.Location = new Point(337, 28);
            toDatePicker.Margin = new Padding(3, 4, 3, 4);
            toDatePicker.Name = "toDatePicker";
            toDatePicker.Size = new Size(194, 27);
            toDatePicker.TabIndex = 3;
            // 
            // dateReportButton
            // 
            dateReportButton.Location = new Point(571, 22);
            dateReportButton.Margin = new Padding(3, 4, 3, 4);
            dateReportButton.Name = "dateReportButton";
            dateReportButton.Size = new Size(137, 36);
            dateReportButton.TabIndex = 4;
            dateReportButton.Text = "Report";
            dateReportButton.Click += dateReportButton_Click;
            // 
            // monthGroupBox
            // 
            monthGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            monthGroupBox.Controls.Add(monthComboBox);
            monthGroupBox.Controls.Add(yearNumeric);
            monthGroupBox.Controls.Add(monthReportButton);
            monthGroupBox.Location = new Point(27, 142);
            monthGroupBox.Margin = new Padding(3, 4, 3, 4);
            monthGroupBox.Name = "monthGroupBox";
            monthGroupBox.Padding = new Padding(3, 4, 3, 4);
            monthGroupBox.Size = new Size(1029, 68);
            monthGroupBox.TabIndex = 2;
            monthGroupBox.TabStop = false;
            monthGroupBox.Text = "Report depend on specific Month:";
            // 
            // monthComboBox
            // 
            monthComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            monthComboBox.Location = new Point(23, 26);
            monthComboBox.Margin = new Padding(3, 4, 3, 4);
            monthComboBox.Name = "monthComboBox";
            monthComboBox.Size = new Size(285, 28);
            monthComboBox.TabIndex = 0;
            // 
            // yearNumeric
            // 
            yearNumeric.Location = new Point(331, 26);
            yearNumeric.Margin = new Padding(3, 4, 3, 4);
            yearNumeric.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            yearNumeric.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            yearNumeric.Name = "yearNumeric";
            yearNumeric.Size = new Size(103, 27);
            yearNumeric.TabIndex = 1;
            yearNumeric.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // monthReportButton
            // 
            monthReportButton.Location = new Point(571, 20);
            monthReportButton.Margin = new Padding(3, 4, 3, 4);
            monthReportButton.Name = "monthReportButton";
            monthReportButton.Size = new Size(137, 36);
            monthReportButton.TabIndex = 2;
            monthReportButton.Text = "Report";
            monthReportButton.Click += monthReportButton_Click;
            // 
            // categoryGroupBox
            // 
            categoryGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            categoryGroupBox.Controls.Add(categoryComboBox);
            categoryGroupBox.Controls.Add(categoryReportButton);
            categoryGroupBox.Location = new Point(27, 218);
            categoryGroupBox.Margin = new Padding(3, 4, 3, 4);
            categoryGroupBox.Name = "categoryGroupBox";
            categoryGroupBox.Padding = new Padding(3, 4, 3, 4);
            categoryGroupBox.Size = new Size(1029, 68);
            categoryGroupBox.TabIndex = 3;
            categoryGroupBox.TabStop = false;
            categoryGroupBox.Text = "Report depend on specific category:";
            // 
            // categoryComboBox
            // 
            categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryComboBox.Location = new Point(23, 26);
            categoryComboBox.Margin = new Padding(3, 4, 3, 4);
            categoryComboBox.Name = "categoryComboBox";
            categoryComboBox.Size = new Size(285, 28);
            categoryComboBox.TabIndex = 0;
            // 
            // categoryReportButton
            // 
            categoryReportButton.Location = new Point(571, 20);
            categoryReportButton.Margin = new Padding(3, 4, 3, 4);
            categoryReportButton.Name = "categoryReportButton";
            categoryReportButton.Size = new Size(137, 36);
            categoryReportButton.TabIndex = 1;
            categoryReportButton.Text = "Report";
            categoryReportButton.Click += categoryReportButton_Click;
            // 
            // productGroupBox
            // 
            productGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            productGroupBox.Controls.Add(productNameTextBox);
            productGroupBox.Controls.Add(productReportButton);
            productGroupBox.Location = new Point(27, 294);
            productGroupBox.Margin = new Padding(3, 4, 3, 4);
            productGroupBox.Name = "productGroupBox";
            productGroupBox.Padding = new Padding(3, 4, 3, 4);
            productGroupBox.Size = new Size(1029, 68);
            productGroupBox.TabIndex = 4;
            productGroupBox.TabStop = false;
            productGroupBox.Text = "Report depend on specific Product name:";
            // 
            // productNameTextBox
            // 
            productNameTextBox.Location = new Point(23, 26);
            productNameTextBox.Margin = new Padding(3, 4, 3, 4);
            productNameTextBox.Name = "productNameTextBox";
            productNameTextBox.Size = new Size(285, 27);
            productNameTextBox.TabIndex = 0;
            // 
            // productReportButton
            // 
            productReportButton.Location = new Point(571, 20);
            productReportButton.Margin = new Padding(3, 4, 3, 4);
            productReportButton.Name = "productReportButton";
            productReportButton.Size = new Size(137, 36);
            productReportButton.TabIndex = 1;
            productReportButton.Text = "Report";
            productReportButton.Click += productReportButton_Click;
            // 
            // customerGroupBox
            // 
            customerGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            customerGroupBox.Controls.Add(customerComboBox);
            customerGroupBox.Controls.Add(customerReportButton);
            customerGroupBox.Location = new Point(27, 370);
            customerGroupBox.Margin = new Padding(3, 4, 3, 4);
            customerGroupBox.Name = "customerGroupBox";
            customerGroupBox.Padding = new Padding(3, 4, 3, 4);
            customerGroupBox.Size = new Size(1029, 68);
            customerGroupBox.TabIndex = 5;
            customerGroupBox.TabStop = false;
            customerGroupBox.Text = "Report depend on specific Customer name:";
            // 
            // customerComboBox
            // 
            customerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            customerComboBox.Location = new Point(23, 26);
            customerComboBox.Margin = new Padding(3, 4, 3, 4);
            customerComboBox.Name = "customerComboBox";
            customerComboBox.Size = new Size(285, 28);
            customerComboBox.TabIndex = 0;
            // 
            // customerReportButton
            // 
            customerReportButton.Location = new Point(571, 20);
            customerReportButton.Margin = new Padding(3, 4, 3, 4);
            customerReportButton.Name = "customerReportButton";
            customerReportButton.Size = new Size(137, 36);
            customerReportButton.TabIndex = 1;
            customerReportButton.Text = "Report";
            customerReportButton.Click += customerReportButton_Click;
            // 
            // categoryCountButton
            // 
            categoryCountButton.Location = new Point(27, 448);
            categoryCountButton.Margin = new Padding(3, 4, 3, 4);
            categoryCountButton.Name = "categoryCountButton";
            categoryCountButton.Size = new Size(246, 40);
            categoryCountButton.TabIndex = 6;
            categoryCountButton.Text = "Products Count by Category";
            categoryCountButton.Click += categoryCountButton_Click;
            // 
            // currentMonthPurchasesButton
            // 
            currentMonthPurchasesButton.Location = new Point(285, 448);
            currentMonthPurchasesButton.Margin = new Padding(3, 4, 3, 4);
            currentMonthPurchasesButton.Name = "currentMonthPurchasesButton";
            currentMonthPurchasesButton.Size = new Size(246, 40);
            currentMonthPurchasesButton.TabIndex = 7;
            currentMonthPurchasesButton.Text = "Current Month Purchases";
            currentMonthPurchasesButton.Click += currentMonthPurchasesButton_Click;
            // 
            // supplierCostButton
            // 
            supplierCostButton.Location = new Point(542, 448);
            supplierCostButton.Margin = new Padding(3, 4, 3, 4);
            supplierCostButton.Name = "supplierCostButton";
            supplierCostButton.Size = new Size(246, 40);
            supplierCostButton.TabIndex = 8;
            supplierCostButton.Text = "Total Purchase Cost by Category";
            supplierCostButton.Click += supplierCostButton_Click;
            // 
            // purchaseReportButton
            // 
            purchaseReportButton.Location = new Point(799, 448);
            purchaseReportButton.Margin = new Padding(3, 4, 3, 4);
            purchaseReportButton.Name = "purchaseReportButton";
            purchaseReportButton.Size = new Size(257, 40);
            purchaseReportButton.TabIndex = 9;
            purchaseReportButton.Text = "Purchase Report";
            purchaseReportButton.Click += purchaseReportButton_Click;
            // 
            // currentMonthSalesButton
            // 
            currentMonthSalesButton.Location = new Point(27, 496);
            currentMonthSalesButton.Margin = new Padding(3, 4, 3, 4);
            currentMonthSalesButton.Name = "currentMonthSalesButton";
            currentMonthSalesButton.Size = new Size(246, 40);
            currentMonthSalesButton.TabIndex = 10;
            currentMonthSalesButton.Text = "Current Month Sales";
            currentMonthSalesButton.Click += currentMonthSalesButton_Click;
            // 
            // exportExcelButton
            // 
            exportExcelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            exportExcelButton.Location = new Point(713, 496);
            exportExcelButton.Margin = new Padding(3, 4, 3, 4);
            exportExcelButton.Name = "exportExcelButton";
            exportExcelButton.Size = new Size(160, 40);
            exportExcelButton.TabIndex = 11;
            exportExcelButton.Text = "Export to Excel";
            exportExcelButton.Click += exportExcelButton_Click;
            // 
            // exportPdfButton
            // 
            exportPdfButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            exportPdfButton.Location = new Point(896, 496);
            exportPdfButton.Margin = new Padding(3, 4, 3, 4);
            exportPdfButton.Name = "exportPdfButton";
            exportPdfButton.Size = new Size(160, 40);
            exportPdfButton.TabIndex = 12;
            exportPdfButton.Text = "Export to PDF";
            exportPdfButton.Click += exportPdfButton_Click;
            // 
            // reportDataGridView
            // 
            reportDataGridView.AllowUserToAddRows = false;
            reportDataGridView.AllowUserToDeleteRows = false;
            reportDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            reportDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            reportDataGridView.BackgroundColor = SystemColors.Window;
            reportDataGridView.ColumnHeadersHeight = 29;
            reportDataGridView.Location = new Point(27, 548);
            reportDataGridView.Margin = new Padding(3, 4, 3, 4);
            reportDataGridView.Name = "reportDataGridView";
            reportDataGridView.ReadOnly = true;
            reportDataGridView.RowHeadersWidth = 51;
            reportDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            reportDataGridView.Size = new Size(1029, 230);
            reportDataGridView.TabIndex = 13;
            // 
            // resultLabel
            // 
            resultLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            resultLabel.AutoSize = true;
            resultLabel.Location = new Point(27, 786);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(77, 20);
            resultLabel.TabIndex = 14;
            resultLabel.Text = "Records: 0";
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1086, 818);
            Controls.Add(titleLabel);
            Controls.Add(dateGroupBox);
            Controls.Add(monthGroupBox);
            Controls.Add(categoryGroupBox);
            Controls.Add(productGroupBox);
            Controls.Add(customerGroupBox);
            Controls.Add(categoryCountButton);
            Controls.Add(currentMonthPurchasesButton);
            Controls.Add(supplierCostButton);
            Controls.Add(purchaseReportButton);
            Controls.Add(currentMonthSalesButton);
            Controls.Add(exportExcelButton);
            Controls.Add(exportPdfButton);
            Controls.Add(reportDataGridView);
            Controls.Add(resultLabel);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1090, 680);
            Name = "ReportForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reports";
            Load += ReportForm_Load;
            dateGroupBox.ResumeLayout(false);
            dateGroupBox.PerformLayout();
            monthGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)yearNumeric).EndInit();
            categoryGroupBox.ResumeLayout(false);
            productGroupBox.ResumeLayout(false);
            productGroupBox.PerformLayout();
            customerGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)reportDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
