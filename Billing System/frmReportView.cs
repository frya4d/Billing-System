using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Billing_System
{
    public partial class frmReportView : Form
    {
        private readonly string reportType;
        private readonly string searchedCategory;

        public frmReportView(string reportType, string searchedCategory = "")
        {
            InitializeComponent();
            this.reportType = reportType;
            this.searchedCategory = searchedCategory;
        }

        private void frmReportView_Load(object sender, EventArgs e)
        {
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (reportType == "Searched")
            {
                Text = "Searched Report";
                lblTitle.Text = $"Searched Report ({searchedCategory})";
                LoadSearchedReport();
            }
            else if (reportType == "SoldProducts")
            {
                Text = "Sold Products Report";
                lblTitle.Text = "All Sold Products";
                LoadSoldProducts();
            }
            else if (reportType == "RemainingStock")
            {
                Text = "Remaining Stock Report";
                lblTitle.Text = "All Remaining Products in Stock";
                LoadRemainingStock();
            }
        }

        private void SetupColumns(params (string Name, string Header, bool IsCurrency)[] columns)
        {
            dataGridView1.Columns.Clear();

            foreach (var (name, header, isCurrency) in columns)
            {
                dataGridView1.Columns.Add(name, header);
                if (isCurrency)
                {
                    dataGridView1.Columns[name]!.DefaultCellStyle.Format = "0.00";
                }
            }
        }

        private void LoadSearchedReport()
        {
            if (string.IsNullOrWhiteSpace(searchedCategory))
            {
                MessageBox.Show("Please search a category in Inventory first!");
                return;
            }

            try
            {
                SetupColumns(
                    ("ID", "ID", false),
                    ("ProductName", "Product Name", false),
                    ("Price", "Price", true),
                    ("QuantityStock", "Quantity_Stock", false),
                    ("QuantitySold", "Quantity_Sold", false),
                    ("QuantityCurrent", "Quantity_Current", false),
                    ("Category", "Category", false),
                    ("TotalSold", "Total_Sold", true),
                    ("Discount", "Discount", true),
                    ("Total", "Total", true)
                );

                string query =
                    "SELECT p.product_id, p.name, p.category, p.price, p.quantity, " +
                    "SUM(ISNULL(td.Quantity, 0)) AS SoldQty, " +
                    "SUM(ISNULL(td.Total, 0)) AS SoldTotal, " +
                    "SUM(ISNULL(td.Total, 0) * ISNULL(t.DiscountPercent, 0) / 100.0) AS DiscountTotal " +
                    "FROM tbl_products p " +
                    "LEFT JOIN TransactionDetails td ON p.product_id = td.ProductID " +
                    "LEFT JOIN [Transaction] t ON td.TransactionID = t.TransactionID " +
                    "WHERE p.category = @category " +
                    "GROUP BY p.product_id, p.name, p.category, p.price, p.quantity " +
                    "ORDER BY p.product_id";

                using (SqlConnection conn = new SqlConnection(Program.connString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@category", searchedCategory);
                    conn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int id = Convert.ToInt32(dr["product_id"]);
                            string name = dr["name"]?.ToString() ?? "";
                            string category = dr["category"]?.ToString() ?? "";
                            decimal price = dr["price"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["price"]);
                            int.TryParse(dr["quantity"]?.ToString(), out int currentQty);

                            int soldQty = Convert.ToInt32(dr["SoldQty"]);
                            decimal soldTotal = Convert.ToDecimal(dr["SoldTotal"]);
                            decimal discount = Convert.ToDecimal(dr["DiscountTotal"]);

                            int stockQty = currentQty + soldQty;
                            decimal total = price * currentQty;

                            dataGridView1.Rows.Add(
                                id,
                                name,
                                price,
                                stockQty,
                                soldQty,
                                currentQty,
                                category,
                                soldTotal,
                                Math.Round(discount, 2),
                                total
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading searched report: " + ex.Message);
            }
        }

        private void LoadSoldProducts()
        {
            try
            {
                SetupColumns(
                    ("ID", "ID", false),
                    ("ProductName", "Product Name", false),
                    ("Category", "Category", false),
                    ("Price", "Price", true),
                    ("QuantitySold", "Quantity Sold", false),
                    ("TotalRevenue", "Total Revenue", true),
                    ("Profit", "Profit", true)
                );

                string query =
                    "SELECT p.product_id, p.name, p.category, p.price, p.cost_price, " +
                    "SUM(ISNULL(td.Quantity, 0)) AS QuantitySold, " +
                    "SUM(ISNULL(td.Total, 0) - (ISNULL(td.Total, 0) * ISNULL(t.DiscountPercent, 0) / 100.0)) AS TotalRevenue " +
                    "FROM tbl_products p " +
                    "INNER JOIN TransactionDetails td ON p.product_id = td.ProductID " +
                    "LEFT JOIN [Transaction] t ON td.TransactionID = t.TransactionID " +
                    "GROUP BY p.product_id, p.name, p.category, p.price, p.cost_price " +
                    "HAVING SUM(ISNULL(td.Quantity, 0)) > 0 " +
                    "ORDER BY QuantitySold DESC, p.product_id ASC";

                using (SqlConnection conn = new SqlConnection(Program.connString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int id = Convert.ToInt32(dr["product_id"]);
                            string name = dr["name"]?.ToString() ?? "";
                            string category = dr["category"]?.ToString() ?? "";
                            decimal price = dr["price"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["price"]);
                            decimal costPrice = dr["cost_price"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["cost_price"]);
                            int qtySold = Convert.ToInt32(dr["QuantitySold"]);
                            decimal totalRevenue = Convert.ToDecimal(dr["TotalRevenue"]);
                            decimal profit = totalRevenue - (costPrice * qtySold);

                            dataGridView1.Rows.Add(
                                id,
                                name,
                                category,
                                price,
                                qtySold,
                                Math.Round(totalRevenue, 2),
                                Math.Round(profit, 2)
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sold products report: " + ex.Message);
            }
        }

        private void LoadRemainingStock()
        {
            try
            {
                SetupColumns(
                    ("ID", "ID", false),
                    ("ProductName", "Product Name", false),
                    ("Category", "Category", false),
                    ("Price", "Price", true),
                    ("CostPrice", "Cost Price", true),
                    ("RemainingQuantity", "Remaining Quantity", false)
                );

                string query = "SELECT product_id, name, category, price, cost_price, quantity FROM tbl_products ORDER BY product_id";

                using (SqlConnection conn = new SqlConnection(Program.connString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int.TryParse(dr["quantity"]?.ToString(), out int qty);
                            if (qty > 0)
                            {
                                int id = Convert.ToInt32(dr["product_id"]);
                                string name = dr["name"]?.ToString() ?? "";
                                string category = dr["category"]?.ToString() ?? "";
                                decimal price = dr["price"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["price"]);
                                decimal costPrice = dr["cost_price"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["cost_price"]);

                                dataGridView1.Rows.Add(id, name, category, price, costPrice, qty);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading remaining stock report: " + ex.Message);
            }
        }
    }
}
