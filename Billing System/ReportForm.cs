using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Billing_System
{
    public partial class ReportForm : Form
    {
        private DataTable? currentTable;

        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object? sender, EventArgs e)
        {
            monthComboBox.Items.Clear();
            for (int i = 1; i <= 12; i++)
                monthComboBox.Items.Add(new DateTime(2000, i, 1).ToString("MMMM"));

            monthComboBox.SelectedIndex = DateTime.Today.Month - 1;
            yearNumeric.Value = Math.Clamp(DateTime.Today.Year, (int)yearNumeric.Minimum, (int)yearNumeric.Maximum);
            fromDatePicker.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            toDatePicker.Value = DateTime.Today;

            LoadCategories();
            LoadCustomers();
        }

        // ================= Helpers =================

        private void LoadCategories()
        {
            const string sql = @"
                SELECT title AS category FROM tbl_categories WHERE LTRIM(RTRIM(ISNULL(title, ''))) <> ''
                UNION
                SELECT category FROM tbl_products WHERE LTRIM(RTRIM(ISNULL(category, ''))) <> ''
                ORDER BY category";

            LoadComboBox(categoryComboBox, sql, "category");
        }

        private void LoadCustomers()
        {
            LoadComboBox(customerComboBox, "SELECT id, name FROM tbl_customer ORDER BY name", "name", "id");
        }

        private void LoadComboBox(ComboBox combo, string sql, string displayColumn, string? valueColumn = null)
        {
            try
            {
                using SqlConnection con = new SqlConnection(Program.connString);
                using SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                combo.DataSource = null;
                combo.DisplayMember = displayColumn;
                combo.ValueMember = valueColumn ?? displayColumn;
                combo.DataSource = dt;
                combo.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load list.\n" + ex.Message);
            }
        }

        private void ShowReport(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using SqlConnection con = new SqlConnection(Program.connString);
                using SqlCommand cmd = new SqlCommand(sql, con);
                using SqlDataAdapter da = new SqlDataAdapter(cmd);

                if (parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                DataTable dt = new DataTable();
                da.Fill(dt);

                currentTable = dt;
                reportDataGridView.DataSource = dt;
                resultLabel.Text = $"Records: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Report could not be loaded.\n" + ex.Message);
            }
        }

        private void ShowSalesReport(string whereClause, params SqlParameter[] parameters)
        {
            string sql = $@"
                SELECT
                    t.TransactionID,
                    ISNULL(c.name, 'Unknown') AS CustomerName,
                    t.SubTotal,
                    t.DiscountPercent,
                    t.Total,
                    t.PaidAmount,
                    t.ReturnAmount,
                    t.AddedDate,
                    ISNULL(u.username, CAST(t.AddedBy AS NVARCHAR(20))) AS AddedBy
                FROM [Transaction] t
                LEFT JOIN tbl_customer c ON c.id = t.CustomerID
                LEFT JOIN tbl_users u ON u.id = t.AddedBy
                WHERE {whereClause}
                ORDER BY t.AddedDate DESC";

            ShowReport(sql, parameters);
        }

        private void ShowProductsReport(string whereClause, params SqlParameter[] parameters)
        {
            string sql = $@"
                SELECT
                    product_id AS ProductID,
                    name AS ProductName,
                    category AS Category,
                    price AS Price,
                    cost_price AS CostPrice,
                    TRY_CONVERT(INT, quantity) AS Quantity,
                    description AS Description,
                    added_date AS AddedDate
                FROM tbl_products
                WHERE {whereClause}
                ORDER BY name";

            ShowReport(sql, parameters);
        }

        private void ShowPurchasesReport(DateTime from, DateTime toExclusive)
        {
            const string sql = @"
                SELECT
                    product_id AS ProductID,
                    name AS ProductName,
                    category AS Category,
                    cost_price AS CostPrice,
                    TRY_CONVERT(INT, quantity) AS Quantity,
                    CAST(ISNULL(cost_price, 0) * ISNULL(TRY_CONVERT(INT, quantity), 0) AS DECIMAL(18, 2)) AS TotalCost,
                    added_by AS AddedBy,
                    added_date AS AddedDate
                FROM tbl_products
                WHERE TRY_CONVERT(DATETIME, added_date) >= @from
                  AND TRY_CONVERT(DATETIME, added_date) < @to
                ORDER BY TRY_CONVERT(DATETIME, added_date) DESC";

            ShowReport(sql,
                new SqlParameter("@from", from),
                new SqlParameter("@to", toExclusive));
        }

        private bool TryGetDateRange(out DateTime from, out DateTime toExclusive)
        {
            from = fromDatePicker.Value.Date;
            DateTime to = toDatePicker.Value.Date;

            if (from > to)
            {
                MessageBox.Show("'From' date must be earlier than or equal to 'To' date.");
                toExclusive = default;
                return false;
            }

            toExclusive = to.AddDays(1);
            return true;
        }

        private static (DateTime Start, DateTime End) GetMonthRange(int year, int month)
        {
            DateTime start = new DateTime(year, month, 1);
            return (start, start.AddMonths(1));
        }

        // ================= Sales & Products Reports =================

        private void dateReportButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetDateRange(out DateTime from, out DateTime to)) return;

            ShowSalesReport("t.AddedDate >= @from AND t.AddedDate < @to",
                new SqlParameter("@from", from),
                new SqlParameter("@to", to));
        }

        private void monthReportButton_Click(object? sender, EventArgs e)
        {
            if (monthComboBox.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a month.");
                return;
            }

            var (start, end) = GetMonthRange((int)yearNumeric.Value, monthComboBox.SelectedIndex + 1);
            ShowSalesReport("t.AddedDate >= @from AND t.AddedDate < @to",
                new SqlParameter("@from", start),
                new SqlParameter("@to", end));
        }

        private void categoryReportButton_Click(object? sender, EventArgs e)
        {
            if (categoryComboBox.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            ShowProductsReport("category = @category",
                new SqlParameter("@category", categoryComboBox.Text));
        }

        private void productReportButton_Click(object? sender, EventArgs e)
        {
            string productName = productNameTextBox.Text.Trim();
            if (productName == "")
            {
                MessageBox.Show("Enter a product name.");
                return;
            }

            ShowProductsReport("name LIKE @name",
                new SqlParameter("@name", $"%{productName}%"));
        }

        private void customerReportButton_Click(object? sender, EventArgs e)
        {
            if (customerComboBox.SelectedIndex < 0 ||
                !int.TryParse(customerComboBox.SelectedValue?.ToString(), out int customerId))
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            ShowSalesReport("t.CustomerID = @customerId",
                new SqlParameter("@customerId", customerId));
        }

        private void categoryCountButton_Click(object? sender, EventArgs e)
        {
            const string sql = @"
                SELECT
                    ISNULL(NULLIF(LTRIM(RTRIM(category)), ''), 'Uncategorized') AS Category,
                    COUNT(*) AS TotalProducts,
                    ISNULL(SUM(TRY_CONVERT(INT, quantity)), 0) AS TotalStock
                FROM tbl_products
                GROUP BY category
                ORDER BY Category";

            ShowReport(sql);
        }

        private void currentMonthSalesButton_Click(object? sender, EventArgs e)
        {
            var (start, end) = GetMonthRange(DateTime.Today.Year, DateTime.Today.Month);
            ShowSalesReport("t.AddedDate >= @from AND t.AddedDate < @to",
                new SqlParameter("@from", start),
                new SqlParameter("@to", end));
        }

        // ================= Purchase & Cost Reports =================

        private void currentMonthPurchasesButton_Click(object? sender, EventArgs e)
        {
            var (start, end) = GetMonthRange(DateTime.Today.Year, DateTime.Today.Month);
            ShowPurchasesReport(start, end);
        }

        private void supplierCostButton_Click(object? sender, EventArgs e)
        {
            const string sql = @"
                SELECT
                    ISNULL(NULLIF(LTRIM(RTRIM(category)), ''), 'Uncategorized') AS Category,
                    COUNT(*) AS ProductsCount,
                    ISNULL(SUM(TRY_CONVERT(INT, quantity)), 0) AS TotalQuantity,
                    CAST(ISNULL(SUM(ISNULL(cost_price, 0) * ISNULL(TRY_CONVERT(INT, quantity), 0)), 0) AS DECIMAL(18, 2)) AS TotalPurchaseCost
                FROM tbl_products
                GROUP BY category
                ORDER BY TotalPurchaseCost DESC";

            ShowReport(sql);
        }

        private void purchaseReportButton_Click(object? sender, EventArgs e)
        {
            if (!TryGetDateRange(out DateTime from, out DateTime to)) return;
            ShowPurchasesReport(from, to);
        }

        // ================= Export =================

        private bool HasData()
        {
            if (currentTable == null || currentTable.Rows.Count == 0 || currentTable.Columns.Count == 0)
            {
                MessageBox.Show("There is no report data to export.");
                return false;
            }
            return true;
        }

        private static string FormatValue(object? value)
        {
            if (value == null || value == DBNull.Value) return "";
            if (value is DateTime dt) return dt.ToString("yyyy-MM-dd HH:mm");
            if (value is decimal dec) return dec.ToString("0.00");
            return Convert.ToString(value) ?? "";
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";

            return value;
        }

        private static string GetReportFilePath(string extension)
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "BillingReports");
            Directory.CreateDirectory(folder);

            return Path.Combine(folder, $"Report_{DateTime.Now:yyyyMMdd_HHmmss_fff}{extension}");
        }

        private static void OpenFile(string filePath)
        {
            for (int i = 0; i < 20 && (!File.Exists(filePath) || new FileInfo(filePath).Length == 0); i++)
                Thread.Sleep(100);

            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }

        private void exportExcelButton_Click(object? sender, EventArgs e)
        {
            if (!HasData() || currentTable == null) return;

            try
            {
                string filePath = GetReportFilePath(".csv");
                StringBuilder sb = new StringBuilder();

                for (int c = 0; c < currentTable.Columns.Count; c++)
                {
                    if (c > 0) sb.Append(',');
                    sb.Append(EscapeCsv(currentTable.Columns[c].ColumnName));
                }
                sb.AppendLine();

                foreach (DataRow row in currentTable.Rows)
                {
                    for (int c = 0; c < currentTable.Columns.Count; c++)
                    {
                        if (c > 0) sb.Append(',');
                        sb.Append(EscapeCsv(FormatValue(row[c])));
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
                OpenFile(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed.\n" + ex.Message);
            }
        }

        private void exportPdfButton_Click(object? sender, EventArgs e)
        {
            if (!HasData() || currentTable == null) return;

            try
            {
                string filePath = GetReportFilePath(".pdf");

                using PrintDocument pd = new PrintDocument();
                pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";

                if (!pd.PrinterSettings.IsValid)
                    throw new Exception("'Microsoft Print to PDF' printer was not found on this computer.");

                pd.PrinterSettings.PrintToFile = true;
                pd.PrinterSettings.PrintFileName = filePath;
                pd.DefaultPageSettings.Landscape = true;

                DataTable table = currentTable;
                int rowIndex = 0;

                pd.BeginPrint += (_, _) => rowIndex = 0;
                pd.PrintPage += (_, ev) =>
                {
                    Rectangle m = ev.MarginBounds;
                    int y = m.Top;

                    using Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
                    using Font headFont = new Font("Segoe UI", 9, FontStyle.Bold);
                    using Font bodyFont = new Font("Segoe UI", 9);
                    using StringFormat sf = new StringFormat
                    {
                        Trimming = StringTrimming.EllipsisCharacter,
                        FormatFlags = StringFormatFlags.NoWrap,
                        LineAlignment = StringAlignment.Center
                    };

                    ev.Graphics!.DrawString("Report - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                        titleFont, Brushes.Black, m.Left, y);
                    y += 40;

                    int cols = table.Columns.Count;
                    int colW = Math.Max(1, m.Width / cols);
                    const int rowH = 26;

                    for (int c = 0; c < cols; c++)
                    {
                        Rectangle r = new Rectangle(m.Left + c * colW, y, colW, rowH);
                        ev.Graphics.FillRectangle(Brushes.LightSteelBlue, r);
                        ev.Graphics.DrawRectangle(Pens.Black, r);
                        ev.Graphics.DrawString(table.Columns[c].ColumnName, headFont, Brushes.Black,
                            new Rectangle(r.X + 3, r.Y, Math.Max(1, r.Width - 6), r.Height), sf);
                    }
                    y += rowH;

                    while (rowIndex < table.Rows.Count && y + rowH <= m.Bottom)
                    {
                        DataRow row = table.Rows[rowIndex];
                        for (int c = 0; c < cols; c++)
                        {
                            Rectangle r = new Rectangle(m.Left + c * colW, y, colW, rowH);
                            ev.Graphics.DrawRectangle(Pens.Gray, r);
                            ev.Graphics.DrawString(FormatValue(row[c]), bodyFont, Brushes.Black,
                                new Rectangle(r.X + 3, r.Y, Math.Max(1, r.Width - 6), r.Height), sf);
                        }

                        y += rowH;
                        rowIndex++;
                    }

                    ev.HasMorePages = rowIndex < table.Rows.Count;
                };

                pd.Print();
                OpenFile(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed.\n" + ex.Message);
            }
        }
    }
}
