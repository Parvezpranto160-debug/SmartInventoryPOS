using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    [Feature("Purchases", 40)]
    public partial class PurchaseForm : Form
    {
        public PurchaseForm()
        {
            InitializeComponent();
            AppTheme.Apply(this, "Purchases", "Receive stock from suppliers and review purchase records");
            AppTheme.AddCard(this, "pnlPurchaseEntry", 24, 126, 350, 590, "Record a purchase");
            AppTheme.AddCard(this, "pnlPurchaseHistory", 396, 126, 760, 590, "Purchase history");
            AppTheme.Set(label1, 50, 180, 285, 22);
            AppTheme.Set(cmbProducts, 50, 204, 285, 34);
            AppTheme.Set(label5, 50, 254, 285, 22);
            AppTheme.Set(cmbSuppliers, 50, 278, 285, 34);
            AppTheme.Set(label2, 50, 328, 285, 22);
            AppTheme.Set(numPurchaseQuantity, 50, 352, 285, 34);
            AppTheme.Set(label3, 50, 402, 285, 22);
            AppTheme.Set(txtUnitCost, 50, 426, 285, 34);
            AppTheme.Set(btnRecordPurchase, 50, 484, 285, 42);
            AppTheme.Set(btnBack, 50, 650, 110, 38);
            AppTheme.Set(label4, 420, 146, 700, 22);
            label4.Visible = false;
            AppTheme.Set(dgvPurchases, 420, 174, 712, 505);
        }

        private void PurchaseForm_Load(object sender, EventArgs e)
        {
            using (var db = new SmartInventoryPOS.Data.AppDbContext())
            {
                cmbProducts.DataSource = db.Products.ToList();
                cmbProducts.DisplayMember = "Name";
                cmbProducts.ValueMember = "Id";
                cmbSuppliers.DataSource = db.Suppliers.ToList();
                cmbSuppliers.DisplayMember = "Name";
                cmbSuppliers.ValueMember = "Id";
                dgvPurchases.DataSource = db.Purchases
                    .OrderByDescending(p => p.PurchaseDate)
                    .ToList();

                dgvPurchases.ReadOnly = true;
                dgvPurchases.AllowUserToAddRows = false;
                dgvPurchases.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
                SetPurchaseColumn("Id", "Purchase #");
                SetPurchaseColumn("ProductId", "Product ID");
                SetPurchaseColumn("Quantity", "Quantity");
                SetPurchaseColumn("UnitCost", "Unit cost");
                SetPurchaseColumn("PurchaseDate", "Date");
                SetPurchaseColumn("SupplierName", "Supplier");
                if (dgvPurchases.Columns["UnitCost"] is { } costColumn)
                    costColumn.DefaultCellStyle.Format = "0.00";

                numPurchaseQuantity.Minimum = 1;
                numPurchaseQuantity.Value = 1;
            }
        }

        private void SetPurchaseColumn(string columnName, string header)
        {
            if (dgvPurchases.Columns[columnName] is { } column)
                column.HeaderText = header;
        }

        private void btnRecordPurchase_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedValue == null)
            {
                MessageBox.Show("Select a product first.");
                return;
            }

            if (!decimal.TryParse(txtUnitCost.Text, out decimal unitCost) || unitCost <= 0)
            {
                MessageBox.Show("Enter a valid purchase cost greater than zero.");
                return;
            }

            try
            {
                using (var db = new SmartInventoryPOS.Data.AppDbContext())
                {
                    int productId = Convert.ToInt32(cmbProducts.SelectedValue);
                    var product = db.Products.Find(productId);

                    if (product == null)
                    {
                        MessageBox.Show("Product not found.");
                        return;
                    }

                    int quantity = Convert.ToInt32(numPurchaseQuantity.Value);

                    product.Quantity += quantity;
                    product.PurchasePrice = unitCost;

                    db.Purchases.Add(new SmartInventoryPOS.Models.Purchase
                    {
                        ProductId = productId,
                        SupplierName = cmbSuppliers.Text,
                        Quantity = quantity,
                        UnitCost = unitCost,
                        PurchaseDate = DateTime.Now
                    });

                    db.SaveChanges();

                    dgvPurchases.DataSource = db.Purchases
                        .OrderByDescending(p => p.PurchaseDate)
                        .ToList();
                }

                MessageBox.Show("Purchase saved and stock updated.");
                txtUnitCost.Clear();
                numPurchaseQuantity.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save purchase. Error: {ex.Message}");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
