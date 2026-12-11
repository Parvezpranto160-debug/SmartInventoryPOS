using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    public partial class SalesForm : Form
    {
        public SalesForm()
        {
            InitializeComponent();
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            using (var db = new SmartInventoryPOS.Data.AppDbContext())
            {
                cmbProducts.DataSource = db.Products.ToList();
                cmbProducts.DisplayMember = "Name";
                cmbProducts.ValueMember = "Id";
                dgvCart.Columns.Clear();
                dgvCart.AutoGenerateColumns = false;
                dgvCart.Columns.Add("ProductId", "Product ID");
                dgvCart.Columns.Add("ProductName", "Product");
                dgvCart.Columns.Add("Quantity", "Quantity");
                dgvCart.Columns.Add("UnitPrice", "Unit Price");
                dgvCart.Columns.Add("LineTotal", "Line Total");
                dgvCart.Columns[0].Visible = false;
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem is not SmartInventoryPOS.Models.Product product)
            {
                MessageBox.Show("Select a product first.");
                return;
            }

            int quantity = (int)numSaleQuantity.Value;

            if (quantity <= 0)
            {
                MessageBox.Show("Enter a quantity greater than zero.");
                return;
            }

            int alreadyInCart = 0;

            foreach (DataGridViewRow cartRow in dgvCart.Rows)
            {
                if (!cartRow.IsNewRow &&
                    Convert.ToInt32(cartRow.Cells["ProductId"].Value) == product.Id)
                {
                    alreadyInCart += Convert.ToInt32(cartRow.Cells["Quantity"].Value);
                }
            }

            if (alreadyInCart + quantity > product.Quantity)
            {
                MessageBox.Show("Not enough stock for this quantity.");
                return;
            }

            dgvCart.Rows.Add(
                product.Id,
                product.Name,
                quantity,
                product.SellingPrice,
                product.SellingPrice * quantity);

            decimal total = 0m;

            foreach (DataGridViewRow cartRow in dgvCart.Rows)
            {
                if (!cartRow.IsNewRow)
                {
                    total += Convert.ToDecimal(cartRow.Cells["LineTotal"].Value);
                }
            }

            lblTotal.Text = $"Total: {total:0.00}";
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            bool hasItems = false;

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (!row.IsNewRow)
                {
                    hasItems = true;
                    break;
                }
            }

            if (!hasItems)
            {
                MessageBox.Show("Add a product to the cart first.");
                return;
            }

            try
            {
                decimal total = 0m;
                string receipt = "Sale completed.\n\n";

                using (var db = new SmartInventoryPOS.Data.AppDbContext())
                {
                    foreach (DataGridViewRow row in dgvCart.Rows)
                    {
                        if (row.IsNewRow)
                        {
                            continue;
                        }

                        int productId = Convert.ToInt32(row.Cells["ProductId"].Value);
                        int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal lineTotal = Convert.ToDecimal(row.Cells["LineTotal"].Value);

                        var product = db.Products.Find(productId);

                        if (product == null || product.Quantity < quantity)
                        {
                            MessageBox.Show("The product is missing or there is not enough stock.");
                            return;
                        }

                        product.Quantity -= quantity;
                        total += lineTotal;
                        receipt += $"{product.Name} x {quantity} = {lineTotal:0.00}\n";
                    }
                    db.Sales.Add(new SmartInventoryPOS.Models.Sale
                    {
                        SaleDate = DateTime.Now,
                        TotalAmount = total
                    });
                    db.SaveChanges();
                }

                SalesForm_Load(this, EventArgs.Empty);
                dgvCart.Rows.Clear();
                lblTotal.Text = "Total: 0.00";
                receipt += $"\nTotal: {total:0.00}";
                MessageBox.Show(receipt, "Sale Receipt");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Could not complete sale. Error: {ex.Message}");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
