using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Billing_System
{
    public partial class frmInventory : Form
    {
        private string searchedCategory = "";

        public frmInventory()
        {
            InitializeComponent();
        }

        private void frmInventory_Load(object sender, EventArgs e)
        {
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Add("ID", "ID");
                dataGridView1.Columns.Add("Product Name", "Product Name");
                dataGridView1.Columns.Add("Price", "Price");
                dataGridView1.Columns.Add("Quantity_Stock", "Quantity_Stock");
                dataGridView1.Columns.Add("Quantity_Sold", "Quantity_Sold");
                dataGridView1.Columns.Add("Quantity_Current", "Quantity_Current");
                dataGridView1.Columns.Add("Category", "Category");
                dataGridView1.Columns.Add("Total_Sold", "Total_Sold");
                dataGridView1.Columns.Add("Discount", "Discount");
                dataGridView1.Columns.Add("Total", "Total");

                dataGridView1.Columns["Price"]!.DefaultCellStyle.Format = "0.00";
                dataGridView1.Columns["Total_Sold"]!.DefaultCellStyle.Format = "0.00";
                dataGridView1.Columns["Discount"]!.DefaultCellStyle.Format = "0.00";
                dataGridView1.Columns["Total"]!.DefaultCellStyle.Format = "0.00";
            }

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadCategories();
            LoadInventory();
        }

        private void LoadCategories()
        {
            comboBox1.Items.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.connString))
                using (SqlCommand cmd = new SqlCommand("SELECT title FROM tbl_categories", conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string title = reader["title"]?.ToString() ?? "";
                            if (title != "")
                            {
                                comboBox1.Items.Add(title);
                            }
                        }
                    }
                }

                comboBox1.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }

        private void LoadInventory(string categoryTitle = "")
        {
            searchedCategory = categoryTitle;

            try
            {
                dataGridView1.Rows.Clear();

                using (SqlConnection conn = new SqlConnection(Program.connString))
                {
                    conn.Open();

                    string productQuery = "SELECT product_id, name, price, quantity, category FROM tbl_products";
                    if (categoryTitle != "")
                    {
                        productQuery += " WHERE category = @category";
                    }

                    DataTable products = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(productQuery, conn))
                    {
                        if (categoryTitle != "")
                        {
                            cmd.Parameters.AddWithValue("@category", categoryTitle);
                        }

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(products);
                    }

                    foreach (DataRow row in products.Rows)
                    {
                        int id = Convert.ToInt32(row["product_id"]);
                        string name = row["name"]?.ToString() ?? "";
                        decimal price = row["price"] == DBNull.Value ? 0 : Convert.ToDecimal(row["price"]);
                        int.TryParse(row["quantity"]?.ToString(), out int currentQty);
                        string category = row["category"]?.ToString() ?? "";

                        int soldQty = 0;
                        decimal soldTotal = 0;
                        decimal discount = 0;

                        string salesQuery = "SELECT td.Quantity, td.Total, t.DiscountPercent " +
                                            "FROM TransactionDetails td " +
                                            "LEFT JOIN [Transaction] t ON td.TransactionID = t.TransactionID " +
                                            "WHERE td.ProductID = @id";

                        using (SqlCommand salesCmd = new SqlCommand(salesQuery, conn))
                        {
                            salesCmd.Parameters.AddWithValue("@id", id);

                            using (SqlDataReader dr = salesCmd.ExecuteReader())
                            {
                                while (dr.Read())
                                {
                                    int qty = dr["Quantity"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Quantity"]);
                                    decimal lineTotal = dr["Total"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Total"]);
                                    decimal percent = dr["DiscountPercent"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["DiscountPercent"]);

                                    soldQty += qty;
                                    soldTotal += lineTotal;
                                    discount += lineTotal * percent / 100;
                                }
                            }
                        }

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
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Please select a category!");
                return;
            }

            LoadInventory(comboBox1.Text.Trim());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmReports frm = new frmReports(searchedCategory);
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = -1;
            comboBox1.Text = "";
            LoadInventory();
        }
    }
}
