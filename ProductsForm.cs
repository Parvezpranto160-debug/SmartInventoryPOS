using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    public partial class ProductsForm : Form
    {
        public ProductsForm()
        {
            InitializeComponent();
        }

        private void btnSaveProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductNameEntry.Text))
            {
                MessageBox.Show("Product name is required.");
                return;
            }

            if (!decimal.TryParse(txtSellingPriceEntry.Text, out decimal sellingPrice) || sellingPrice <= 0)
            {
                MessageBox.Show("Enter a valid selling price greater than zero.");
                return;
            }

            if (!int.TryParse(txtQuantityEntry.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Enter a valid quantity. It can be zero or more.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCategoryEntry.Text))
            {
                MessageBox.Show("Enter a category.");
                return;
            }

            if (!decimal.TryParse(txtPurchasePriceEntry.Text, out decimal purchasePrice) || purchasePrice < 0)
            {
                MessageBox.Show("Enter a valid purchase price. It can be zero or more.");
                return;
            }

            if (!int.TryParse(txtMinimumStockEntry.Text, out int minimumStock) || minimumStock < 0)
            {
                MessageBox.Show("Enter a valid minimum stock. It can be zero or more.");
                return;
            }
            try
            {
                var product = new SmartInventoryPOS.Models.Product
                {
                    Name = txtProductNameEntry.Text.Trim(),
                    Category = txtCategoryEntry.Text.Trim(),
                    PurchasePrice = purchasePrice,
                    SellingPrice = sellingPrice,
                    Quantity = quantity,
                    MinimumStock = minimumStock
                };

                using (var db = new SmartInventoryPOS.Data.AppDbContext())
                {
                    if (btnSaveProduct.Tag is int productId)
                    {
                        var existingProduct = db.Products.Find(productId);

                        if (existingProduct == null)
                        {
                            MessageBox.Show("Selected product no longer exists.");
                            btnSaveProduct.Tag = null;
                            btnSaveProduct.Text = "Save Product";
                            return;
                        }

                        existingProduct.Name = product.Name;
                        existingProduct.Category = product.Category;
                        existingProduct.PurchasePrice = product.PurchasePrice;
                        existingProduct.SellingPrice = product.SellingPrice;
                        existingProduct.Quantity = product.Quantity;
                        existingProduct.MinimumStock = product.MinimumStock;
                    }
                    else
                    {
                        db.Products.Add(product);
                    }
                    db.SaveChanges();
                    btnSaveProduct.Tag = null;
                    btnSaveProduct.Text = "Save Product";
                }
                ProductsForm_Load(this, EventArgs.Empty);
                MessageBox.Show("Product saved to the database.");
                txtProductNameEntry.Clear();
                txtSellingPriceEntry.Clear();
                txtQuantityEntry.Clear();
                txtCategoryEntry.Clear();
                txtPurchasePriceEntry.Clear();
                txtMinimumStockEntry.Clear();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Could not save product. Error: {ex.Message}");
            }
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var db = new SmartInventoryPOS.Data.AppDbContext())
                {
                    var products = db.Products.ToList();
                    dgvProducts.DataSource = products;

                    foreach (DataGridViewRow row in dgvProducts.Rows)
                    {
                        if (row.DataBoundItem is SmartInventoryPOS.Models.Product product &&
                            product.Quantity <= product.MinimumStock)
                        {
                            row.DefaultCellStyle.BackColor = Color.MistyRose;
                            row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Could not load products. Error: {ex.Message}");
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null || dgvProducts.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select a product from the list first.");
                return;
            }

            int productId = Convert.ToInt32(
                dgvProducts.CurrentRow.Cells["Id"].Value);

            DialogResult answer = MessageBox.Show(
                "Delete the selected product? This cannot be undone.",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var db = new SmartInventoryPOS.Data.AppDbContext())
                {
                    var product = db.Products.Find(productId);

                    if (product == null)
                    {
                        MessageBox.Show("This product was not found.");
                        ProductsForm_Load(this, EventArgs.Empty);
                        return;
                    }

                    db.Products.Remove(product);
                    db.SaveChanges();
                }

                ProductsForm_Load(this, EventArgs.Empty);
                MessageBox.Show("Product deleted.");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Could not delete product. Error: {ex.Message}");
            }
        }

        private void txtSellingPrice_Click(object sender, EventArgs e)
        {

        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null || dgvProducts.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select a product from the list first.");
                return;
            }

            int productId = Convert.ToInt32(
                dgvProducts.CurrentRow.Cells["Id"].Value);

            try
            {
                using (var db = new SmartInventoryPOS.Data.AppDbContext())
                {
                    var product = db.Products.Find(productId);

                    if (product == null)
                    {
                        MessageBox.Show("This product was not found.");
                        ProductsForm_Load(this, EventArgs.Empty);
                        return;
                    }

                    txtProductNameEntry.Text = product.Name;
                    txtCategoryEntry.Text = product.Category;
                    txtPurchasePriceEntry.Text = product.PurchasePrice.ToString();
                    txtSellingPriceEntry.Text = product.SellingPrice.ToString();
                    txtQuantityEntry.Text = product.Quantity.ToString();
                    txtMinimumStockEntry.Text = product.MinimumStock.ToString();

                    btnSaveProduct.Tag = product.Id;
                    btnSaveProduct.Text = "Update Product";
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Could not load product. Error: {ex.Message}");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
