using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    [Feature("New Sale", 20)]
    public partial class SalesForm : Form
    {
        public SalesForm()
        {
            InitializeComponent();
            AppTheme.Apply(this, "New sale", "Add products to the cart, choose a customer and record payment");
            AppTheme.AddCard(this, "pnlSaleDetails", 24, 126, 405, 590, "Sale details");
            AppTheme.AddCard(this, "pnlSaleCart", 450, 126, 706, 590, "Current cart");
            AppTheme.Set(lblCustomer, 52, 180, 330, 22);
            AppTheme.Set(cmbCustomers, 52, 204, 345, 34);
            AppTheme.Set(label1, 52, 254, 330, 22);
            AppTheme.Set(cmbProducts, 52, 278, 345, 34);
            AppTheme.Set(label2, 52, 328, 330, 22);
            AppTheme.Set(numSaleQuantity, 52, 352, 345, 34);
            AppTheme.Set(lblAmountPaid, 52, 402, 330, 22);
            AppTheme.Set(numAmountPaid, 52, 426, 345, 34);
            AppTheme.Set(btnAddToCart, 52, 484, 345, 40);
            AppTheme.Set(btnCompleteSale, 52, 538, 345, 42);
            AppTheme.Set(btnBack, 52, 650, 110, 38);
            AppTheme.Set(dgvCart, 474, 174, 658, 440);
            AppTheme.Set(lblTotal, 474, 632, 300, 34);
            lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotal.ForeColor = AppTheme.Navy;
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            using (var db = new SmartInventoryPOS.Data.AppDbContext())
            {
                cmbCustomers.DataSource = db.Customers.OrderBy(customer => customer.Name).ToList();
                cmbCustomers.DisplayMember = "Name";
                cmbCustomers.ValueMember = "Id";
                cmbCustomers.SelectedIndex = -1;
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
            if (total > numAmountPaid.Maximum)
                numAmountPaid.Maximum = total;
            numAmountPaid.Value = total;
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            bool hasItems = false;
            var billItems = new List<(string ItemName, int Qty, decimal UnitPrice)>();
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
                    int? customerId = cmbCustomers.SelectedIndex >= 0 && cmbCustomers.SelectedValue is int selectedCustomerId
                        ? selectedCustomerId
                        : null;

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
                        decimal unitPrice = quantity > 0 ? lineTotal / quantity : product.SellingPrice;
                        billItems.Add((product.Name, quantity, unitPrice));
                        product.Quantity -= quantity;
                        total += lineTotal;
                        receipt += $"{product.Name} x {quantity} = {lineTotal:0.00}\n";
                    }

                    decimal amountPaid = numAmountPaid.Value;
                    if (amountPaid > total)
                    {
                        MessageBox.Show("Amount paid cannot be greater than the sale total.");
                        return;
                    }
                    if (amountPaid < total && customerId == null)
                    {
                        MessageBox.Show("Select a customer before recording an unpaid balance.");
                        return;
                    }

                    db.Sales.Add(new SmartInventoryPOS.Models.Sale
                    {
                        SaleDate = DateTime.Now,
                        TotalAmount = total,
                        AmountPaid = amountPaid,
                        CustomerId = customerId
                    });
                    db.SaveChanges();
                    string customerText = string.IsNullOrWhiteSpace(cmbCustomers.Text)
    ? "Walk-in Customer"
    : cmbCustomers.Text.Trim();

                    using var invoiceForm = new InvoiceForm(
                        $"INV-{DateTime.Now:yyyyMMddHHmmss}",
                        DateTime.Now,
                        customerText,
                        billItems,
                        numAmountPaid.Value);

                    invoiceForm.ShowDialog();
                }

                SalesForm_Load(this, EventArgs.Empty);
                dgvCart.Rows.Clear();
                lblTotal.Text = "Total: 0.00";
                numAmountPaid.Value = 0;
                cmbCustomers.SelectedIndex = -1;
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
