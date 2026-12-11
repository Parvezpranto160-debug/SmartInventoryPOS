using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    public partial class PurchaseForm : Form
    {
        public PurchaseForm()
        {
            InitializeComponent();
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

                numPurchaseQuantity.Minimum = 1;
                numPurchaseQuantity.Value = 1;
            }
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
