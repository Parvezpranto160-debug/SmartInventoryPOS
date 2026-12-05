using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartInventoryPOS.Data;

namespace SmartInventoryPOS
{
    [Feature("Reports", 70)]
    public partial class ReportsForm : Form
    {
        private Label lblTotalProducts = new Label();
        private Label lblLowStock = new Label();
        private Label lblTotalSales = new Label();
        private Label lblTotalPurchases = new Label();
        private Label lblTotalDue = new Label();
        private DataGridView dgvLowStock = new DataGridView();
        private Button btnRefresh = new Button();
        private Button btnBack = new Button();

        public ReportsForm()
        {
            InitializeComponent();
            BuildReportUI();
            this.Load += ReportsForm_Load;
        }

        private void BuildReportUI()
        {
            AppTheme.Apply(this, "Reports & Summary", "Quick overview of sales, purchases, stock and customer due");
            AppTheme.AddCard(this, "pnlSummary", 24, 126, 360, 590, "Business summary");
            AppTheme.AddCard(this, "pnlLowStock", 406, 126, 750, 590, "Low stock products (Stock <= 5)");

            lblTotalProducts = CreateSummaryLabel(50, 185, "Total Products: 0");
            lblLowStock = CreateSummaryLabel(50, 235, "Low Stock Items: 0");
            lblTotalSales = CreateSummaryLabel(50, 285, "Total Sales: 0.00");
            lblTotalPurchases = CreateSummaryLabel(50, 335, "Total Purchases: 0.00");
            lblTotalDue = CreateSummaryLabel(50, 385, "Customer Due: 0.00");

            btnRefresh.Name = "btnRefresh";
            btnRefresh.Text = "Refresh";
            btnRefresh.Size = new Size(140, 38);
            btnRefresh.Location = new Point(50, 460);
            AppTheme.StyleControl(btnRefresh);
            btnRefresh.Click += (s, e) => LoadReportData();
            Controls.Add(btnRefresh);
            btnRefresh.BringToFront();

            btnBack.Name = "btnBack";
            btnBack.Text = "Back";
            btnBack.Size = new Size(140, 38);
            btnBack.Location = new Point(210, 460);
            AppTheme.StyleControl(btnBack);
            btnBack.Click += (s, e) => this.Close();
            Controls.Add(btnBack);
            btnBack.BringToFront();

            dgvLowStock.Name = "dgvLowStock";
            dgvLowStock.Location = new Point(430, 174);
            dgvLowStock.Size = new Size(702, 510);
            dgvLowStock.ReadOnly = true;
            dgvLowStock.AllowUserToAddRows = false;
            dgvLowStock.AllowUserToDeleteRows = false;
            dgvLowStock.RowHeadersVisible = false;
            dgvLowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AppTheme.StyleControl(dgvLowStock);
            Controls.Add(dgvLowStock);
            dgvLowStock.BringToFront();
        }

        private Label CreateSummaryLabel(int x, int y, string text)
        {
            var lbl = new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(x, y)
            };
            Controls.Add(lbl);
            lbl.BringToFront();
            return lbl;
        }

        private void ReportsForm_Load(object? sender, EventArgs e)
        {
            LoadReportData();
        }

        private void LoadReportData()
        {
            try
            {
                using var db = new AppDbContext();

                var products = db.Products.ToList();
                var sales = db.Sales.ToList();
                var purchases = db.Purchases.ToList();

                int totalProducts = products.Count;
                var lowStockList = products
                    .Where(p => p.Quantity <= 5)
                    .OrderBy(p => p.Quantity)
                    .Select(p => new
                    {
                        p.Id,
                        Product = p.Name,
                        Stock = p.Quantity,
                        Price = p.SellingPrice
                    })
                    .ToList();

                decimal totalSales = sales.Sum(s => s.TotalAmount);
                decimal totalDue = sales.Sum(s => Math.Max(0m, s.TotalAmount - s.AmountPaid));
                decimal totalPurchases = purchases.Sum(p => p.Quantity * p.UnitCost);

                lblTotalProducts.Text = $"Total Products: {totalProducts}";
                lblLowStock.Text = $"Low Stock Items: {lowStockList.Count}";
                lblTotalSales.Text = $"Total Sales: {totalSales:0.00}";
                lblTotalPurchases.Text = $"Total Purchases: {totalPurchases:0.00}";
                lblTotalDue.Text = $"Customer Due: {totalDue:0.00}";

                dgvLowStock.DataSource = lowStockList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load report. Error: {ex.Message}", "Reports",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}