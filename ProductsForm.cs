using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    [Feature("Products", 10)]
    public partial class ProductsForm : Form
    {
        public ProductsForm()
        {
            InitializeComponent();
            AppTheme.Apply(this, "Products", "Create products and keep an eye on available stock");
            AppTheme.AddCard(this, "pnlProductDetails", 24, 126, 330, 590, "Product details");
            AppTheme.AddCard(this, "pnlProductList", 376, 126, 780, 590, "Product inventory");
            AppTheme.Set(txtProductName, 48, 180, 270, 22);
            AppTheme.Set(txtProductNameEntry, 48, 203, 270, 32);
            AppTheme.Set(label1, 48, 249, 270, 22);
            AppTheme.Set(txtCategoryEntry, 48, 272, 270, 32);
            AppTheme.Set(label2, 48, 318, 270, 22);
            AppTheme.Set(txtPurchasePriceEntry, 48, 341, 270, 32);
            AppTheme.Set(txtSellingPrice, 48, 387, 270, 22);
            AppTheme.Set(txtSellingPriceEntry, 48, 410, 270, 32);
            AppTheme.Set(txtQuantity, 48, 456, 270, 22);
            AppTheme.Set(txtQuantityEntry, 48, 479, 270, 32);
            AppTheme.Set(label3, 48, 525, 270, 22);
            AppTheme.Set(txtMinimumStockEntry, 48, 548, 270, 32);
            AppTheme.Set(btnSaveProduct, 48, 605, 128, 38);
            AppTheme.Set(btnEditProduct, 190, 605, 128, 38);
            AppTheme.Set(btnDeleteProduct, 48, 656, 128, 38);
            AppTheme.Set(btnBack, 190, 656, 128, 38);
            AppTheme.Set(dgvProducts, 398, 174, 736, 505);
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
                    SetColumnHeader("Id", "ID");
                    SetColumnHeader("Name", "Product");
                    SetColumnHeader("PurchasePrice", "Cost price");
                    SetColumnHeader("SellingPrice", "Sell price");
                    SetColumnHeader("Quantity", "In stock");
                    SetColumnHeader("MinimumStock", "Low-stock limit");
                    SetMoneyFormat("PurchasePrice");
                    SetMoneyFormat("SellingPrice");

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

        private void SetColumnHeader(string columnName, string header)
        {
            if (dgvProducts.Columns[columnName] is { } column)
                column.HeaderText = header;
        }

        private void SetMoneyFormat(string columnName)
        {
            if (dgvProducts.Columns[columnName] is { } column)
                column.DefaultCellStyle.Format = "0.00";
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
