using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Billing_System
{
    public partial class frmReportView : Form
    {
        private string reportType;

        public frmReportView(string reportType)
        {
            InitializeComponent();
            this.reportType = reportType;
        }

        private void frmReportView_Load(object sender, EventArgs e)
        {
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (reportType == "Daily")
            {
                Text = "Daily Sales Report";
                lblTitle.Text = "Daily Sales Report";
                dtpDate.Visible = true;
                btnFilter.Visible = true;
                btnShowAll.Visible = true;
                LoadDailySales(false);
            }
            else if (reportType == "Monthly")
            {
                Text = "Monthly Sales Report";
                lblTitle.Text = "Monthly Sales Report";
                dtpDate.Format = DateTimePickerFormat.Custom;
                dtpDate.CustomFormat = "yyyy-MM";
                dtpDate.ShowUpDown = true;
                dtpDate.Visible = true;
                btnFilter.Visible = true;
                btnShowAll.Visible = true;
                LoadMonthlySales(false);
            }
            else if (reportType == "CustomerWise")
            {
                Text = "Customer-wise Report";
                lblTitle.Text = "Customer-wise Report";
                LoadCustomerWise();
            }
            else if (reportType == "ProductWise")
            {
                Text = "Product-wise Report";
                lblTitle.Text = "Product-wise Report";
                LoadProductWise();
            }
            else if (reportType == "OutOfStock")
            {
                Text = "Out-of-Stock Report";
                lblTitle.Text = "Out-of-Stock Report";
                LoadOutOfStock();
            }
            else if (reportType == "AllCustomers")
            {
                Text = "Customer Report";
                lblTitle.Text = "All Customers";
                LoadAllCustomers();
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (reportType == "Daily")
            {
                LoadDailySales(true);
            }
            else if (reportType == "Monthly")
            {
                LoadMonthlySales(true);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            if (reportType == "Daily")
            {
                LoadDailySales(false);
            }
            else if (reportType == "Monthly")
            {
                LoadMonthlySales(false);
            }
        }

        private void LoadDailySales(bool filterByDate)
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("BillNumber", "Bill Number");
                dataGridView1.Columns.Add("DateTime", "Date & Time");
                dataGridView1.Columns.Add("CustomerName", "Customer Name");
                dataGridView1.Columns.Add("TotalAmount", "Total Amount");
                dataGridView1.Columns.Add("Discount", "Discount");

                dataGridView1.Columns["TotalAmount"]!.DefaultCellStyle.Format = "0.00";
                dataGridView1.Columns["Discount"]!.DefaultCellStyle.Format = "0.00";

                string query = "SELECT t.TransactionID, t.AddedDate, c.name, t.SubTotal, t.Total " +
                               "FROM [Transaction] t " +
                               "LEFT JOIN tbl_customer c ON t.CustomerID = c.id " +
                               "ORDER BY t.AddedDate DESC";

                using (SqlConnection conn = new SqlConnection(Program.connString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            DateTime date = Convert.ToDateTime(dr["AddedDate"]);
                            if (filterByDate && date.Date != dtpDate.Value.Date)
                                continue;

                            int billNo = Convert.ToInt32(dr["TransactionID"]);
                            string customer = dr["name"]?.ToString() ?? "";
                            decimal subTotal = dr["SubTotal"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["SubTotal"]);
                            decimal total = dr["Total"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Total"]);
                            decimal discount = subTotal - total;

                            dataGridView1.Rows.Add(billNo, date.ToString("yyyy-MM-dd HH:mm"), customer, total, discount);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading daily sales: " + ex.Message);
            }
        }

        private void LoadMonthlySales(bool filterByMonth)
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("Month", "Month");
                dataGridView1.Columns.Add("TotalInvoices", "Total invoices");
                dataGridView1.Columns.Add("TotalSales", "Total sales");
                dataGridView1.Columns.Add("TotalDiscount", "Total discount");
                dataGridView1.Columns.Add("ProfitEstimate", "Profit estimate");

                dataGridView1.Columns["TotalSales"]!.DefaultCellStyle.Format = "0.00";
                dataGridView1.Columns["TotalDiscount"]!.DefaultCellStyle.Format = "0.00";
                dataGridView1.Columns["ProfitEstimate"]!.DefaultCellStyle.Format = "0.00";

                using (SqlConnection conn = new SqlConnection(Program.connString))
                {
                    conn.Open();

                    DataTable transactions = new DataTable();
                    string query = "SELECT TransactionID, SubTotal, Total, AddedDate FROM [Transaction] ORDER BY AddedDate DESC";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(transactions);
                    }

                    List<string> months = new List<string>();
                    if (filterByMonth)
                    {
                        months.Add(dtpDate.Value.ToString("yyyy-MM"));
                    }
                    else
                    {
                        foreach (DataRow row in transactions.Rows)
                        {
                            string m = Convert.ToDateTime(row["AddedDate"]).ToString("yyyy-MM");
                            if (!months.Contains(m))
                            {
                                months.Add(m);
                            }
                        }
                    }

                    foreach (string month in months)
                    {
                        int invoices = 0;
                        decimal totalSales = 0;
                        decimal totalDiscount = 0;
                        decimal totalCost = 0;

                        foreach (DataRow row in transactions.Rows)
                        {
                            DateTime date = Convert.ToDateTime(row["AddedDate"]);
                            if (date.ToString("yyyy-MM") != month)
                                continue;

                            int tid = Convert.ToInt32(row["TransactionID"]);
                            decimal subTotal = row["SubTotal"] == DBNull.Value ? 0 : Convert.ToDecimal(row["SubTotal"]);
                            decimal total = row["Total"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Total"]);

                            invoices++;
                            totalSales += total;
                            totalDiscount += subTotal - total;
                            totalCost += GetTransactionCost(conn, tid);
                        }

                        decimal profitEstimate = totalSales - totalCost;
                        dataGridView1.Rows.Add(month, invoices, totalSales, totalDiscount, profitEstimate);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading monthly sales: " + ex.Message);
            }
        }

        private decimal GetTransactionCost(SqlConnection conn, int transactionId)
        {
            decimal cost = 0;
            string query = "SELECT td.Quantity, p.cost_price " +
                           "FROM TransactionDetails td " +
                           "LEFT JOIN tbl_products p ON td.ProductID = p.product_id " +
                           "WHERE td.TransactionID = @tid";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@tid", transactionId);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        int qty = dr["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Quantity"]);
                        decimal costPrice = dr["cost_price"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["cost_price"]);
                        cost += qty * costPrice;
                    }
                }
            }

            return cost;
        }

        private void LoadCustomerWise()
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("CustomerName", "Customer Name");
                dataGridView1.Columns.Add("NumberOfBills", "Number of bills");
                dataGridView1.Columns.Add("TotalSpent", "Total amount spent");
                dataGridView1.Columns.Add("LastPurchaseDate", "Last purchase date");

                dataGridView1.Columns["TotalSpent"]!.DefaultCellStyle.Format = "0.00";

                using (SqlConnection conn = new SqlConnection(Program.connString))
                {
                    conn.Open();

                    DataTable customers = new DataTable();
                    using (SqlCommand cmd = new SqlCommand("SELECT id, name FROM tbl_customer", conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(customers);
                    }

                    foreach (DataRow row in customers.Rows)
                    {
                        int cid = Convert.ToInt32(row["id"]);
                        string name = row["name"]?.ToString() ?? "";

                        int bills = 0;
                        decimal totalSpent = 0;
                        DateTime? lastDate = null;

                        string query = "SELECT Total, AddedDate FROM [Transaction] WHERE CustomerID = @cid";
                        using (SqlCommand transCmd = new SqlCommand(query, conn))
                        {
                            transCmd.Parameters.AddWithValue("@cid", cid);

                            using (SqlDataReader dr = transCmd.ExecuteReader())
                            {
                                while (dr.Read())
                                {
                                    bills++;
                                    totalSpent += dr["Total"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Total"]);

                                    if (dr["AddedDate"] != DBNull.Value)
                                    {
                                        DateTime d = Convert.ToDateTime(dr["AddedDate"]);
                                        if (lastDate == null || d > lastDate)
                                        {
                                            lastDate = d;
                                        }
                                    }
                                }
                            }
                        }

                        string lastDateText = lastDate == null ? "-" : lastDate.Value.ToString("yyyy-MM-dd HH:mm");
                        dataGridView1.Rows.Add(name, bills, totalSpent, lastDateText);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer report: " + ex.Message);
            }
        }

        private void LoadProductWise()
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("ProductName", "Product Name");
                dataGridView1.Columns.Add("QuantitySold", "Quantity Sold");
                dataGridView1.Columns.Add("TotalRevenue", "Total Revenue");
                dataGridView1.Columns.Add("ProfitPerProduct", "Profit per product");

                dataGridView1.Columns["TotalRevenue"]!.DefaultCellStyle.Format = "0.00";
                dataGridView1.Columns["ProfitPerProduct"]!.DefaultCellStyle.Format = "0.00";

                using (SqlConnection conn = new SqlConnection(Program.connString))
                {
                    conn.Open();

                    DataTable products = new DataTable();
                    using (SqlCommand cmd = new SqlCommand("SELECT product_id, name, cost_price FROM tbl_products", conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(products);
                    }

                    foreach (DataRow row in products.Rows)
                    {
                        int pid = Convert.ToInt32(row["product_id"]);
                        string name = row["name"]?.ToString() ?? "";
                        decimal costPrice = row["cost_price"] == DBNull.Value ? 0 : Convert.ToDecimal(row["cost_price"]);

                        int qtySold = 0;
                        decimal totalRevenue = 0;

                        string salesQuery = "SELECT td.Quantity, td.Total, t.DiscountPercent " +
                                            "FROM TransactionDetails td " +
                                            "LEFT JOIN [Transaction] t ON td.TransactionID = t.TransactionID " +
                                            "WHERE td.ProductID = @pid";

                        using (SqlCommand salesCmd = new SqlCommand(salesQuery, conn))
                        {
                            salesCmd.Parameters.AddWithValue("@pid", pid);

                            using (SqlDataReader dr = salesCmd.ExecuteReader())
                            {
                                while (dr.Read())
                                {
                                    int qty = dr["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Quantity"]);
                                    decimal lineTotal = dr["Total"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Total"]);
                                    decimal percent = dr["DiscountPercent"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["DiscountPercent"]);

                                    qtySold += qty;
                                    totalRevenue += lineTotal - (lineTotal * percent / 100);
                                }
                            }
                        }

                        decimal profit = totalRevenue - (costPrice * qtySold);
                        dataGridView1.Rows.Add(name, qtySold, Math.Round(totalRevenue, 2), Math.Round(profit, 2));
                    }
                }

                dataGridView1.Sort(dataGridView1.Columns["QuantitySold"]!, ListSortDirection.Descending);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product report: " + ex.Message);
            }
        }

        private void LoadOutOfStock()
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("ID", "ID");
                dataGridView1.Columns.Add("ProductName", "Product Name");
                dataGridView1.Columns.Add("Category", "Category");
                dataGridView1.Columns.Add("Price", "Price");
                dataGridView1.Columns.Add("CostPrice", "Cost Price");
                dataGridView1.Columns.Add("Quantity", "Quantity");

                dataGridView1.Columns["Price"]!.DefaultCellStyle.Format = "0.00";
                dataGridView1.Columns["CostPrice"]!.DefaultCellStyle.Format = "0.00";

                using (SqlConnection conn = new SqlConnection(Program.connString))
                using (SqlCommand cmd = new SqlCommand("SELECT product_id, name, category, price, cost_price, quantity FROM tbl_products", conn))
                {
                    conn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int.TryParse(dr["quantity"]?.ToString(), out int qty);
                            if (qty <= 0)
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
                MessageBox.Show("Error loading out-of-stock report: " + ex.Message);
            }
        }

        private void LoadAllCustomers()
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("CustomerName", "Customer name");
                dataGridView1.Columns.Add("PhoneNo", "Phone No.");
                dataGridView1.Columns.Add("Address", "Address");

                using (SqlConnection conn = new SqlConnection(Program.connString))
                using (SqlCommand cmd = new SqlCommand("SELECT name, contact, address FROM tbl_customer", conn))
                {
                    conn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string name = dr["name"]?.ToString() ?? "";
                            string phone = dr["contact"]?.ToString() ?? "";
                            string address = dr["address"]?.ToString() ?? "";

                            dataGridView1.Rows.Add(name, phone, address);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }
    }
}
