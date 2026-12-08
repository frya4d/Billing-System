namespace Billing_System
{
    partial class frmReportView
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
            lblTitle = new Label();
            dtpDate = new DateTimePicker();
            btnFilter = new Button();
            btnShowAll = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(120, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Report";
            // 
            // dtpDate
            // 
            dtpDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(520, 18);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(160, 27);
            dtpDate.TabIndex = 1;
            dtpDate.Visible = false;
            // 
            // btnFilter
            // 
            btnFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFilter.Location = new Point(690, 16);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(95, 30);
            btnFilter.TabIndex = 2;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Visible = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnShowAll.Location = new Point(795, 16);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(105, 30);
            btnShowAll.TabIndex = 3;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Visible = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(20, 60);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(880, 440);
            dataGridView1.TabIndex = 4;
            // 
            // frmReportView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 520);
            Controls.Add(dataGridView1);
            Controls.Add(btnShowAll);
            Controls.Add(btnFilter);
            Controls.Add(dtpDate);
            Controls.Add(lblTitle);
            Name = "frmReportView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Report View";
            Load += frmReportView_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private DateTimePicker dtpDate;
        private Button btnFilter;
        private Button btnShowAll;
        private DataGridView dataGridView1;
    }
}
