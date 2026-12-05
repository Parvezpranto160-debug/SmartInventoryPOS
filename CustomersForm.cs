using Microsoft.EntityFrameworkCore;
using SmartInventoryPOS.Models;

namespace SmartInventoryPOS
{
    [Feature("Customers", 60)]
    public partial class CustomersForm : Form
    {
        
        public CustomersForm()
        {
            InitializeComponent();
            AppTheme.Apply(this, "Customers", "Manage customer contacts, sales and payment history");
            AppTheme.AddCard(this, "pnlCustomerDetails", 24, 126, 300, 590, "Customer details");
            AppTheme.AddCard(this, "pnlCustomerList", 346, 126, 810, 292, "Customer directory");
            AppTheme.AddCard(this, "pnlCustomerHistory", 346, 432, 810, 284);
            lblTitle.Visible = false;
            lblSubtitle.Visible = false;
            AppTheme.Set(lblName, 48, 180, 250, 22);
            AppTheme.Set(txtCustomerName, 48, 203, 250, 32);
            AppTheme.Set(lblPhone, 48, 250, 250, 22);
            AppTheme.Set(txtCustomerPhone, 48, 273, 250, 32);
            AppTheme.Set(lblEmail, 48, 320, 250, 22);
            AppTheme.Set(txtCustomerEmail, 48, 343, 250, 32);
            AppTheme.Set(lblAddress, 48, 390, 250, 22);
            AppTheme.Set(txtCustomerAddress, 48, 413, 250, 54);
            AppTheme.Set(btnSaveCustomer, 48, 490, 120, 38);
            AppTheme.Set(btnClearCustomer, 178, 490, 120, 38);
            AppTheme.Set(btnDeleteCustomer, 48, 540, 120, 38);
            AppTheme.Set(btnBack, 178, 540, 120, 38);
            AppTheme.Set(dgvCustomers, 370, 174, 762, 218);
            AppTheme.Set(lblHistoryTitle, 370, 448, 740, 25);
            AppTheme.Set(lblCustomerTotals, 370, 478, 740, 22);
            AppTheme.Set(dgvCustomerSales, 370, 508, 762, 178);
            AppTheme.StyleControl(dgvCustomers);
            AppTheme.StyleControl(dgvCustomerSales);
            AppTheme.StyleControl(btnSaveCustomer);
            AppTheme.StyleControl(btnClearCustomer);
            AppTheme.StyleControl(btnDeleteCustomer);
            AppTheme.StyleControl(btnBack);
        }

        private void CustomersForm_Load(object sender, EventArgs e)
        {
            RefreshCustomers();
            ConfigureGrid(dgvCustomers);
            ConfigureGrid(dgvCustomerSales);
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
        }

        private void RefreshCustomers(int? selectCustomerId = null)
        {
            using var db = new Data.AppDbContext();
            var customers = db.Customers
                .Include(customer => customer.Sales)
                .OrderBy(customer => customer.Name)
                .ToList()
                .Select(customer => new CustomerListItem
                {
                    Id = customer.Id,
                    Name = customer.Name,
                    Phone = customer.Phone,
                    Email = customer.Email,
                    Address = customer.Address,
                    Purchases = customer.Sales.Count,
                    TotalSpent = customer.Sales.Sum(sale => sale.TotalAmount),
                    Due = customer.Sales.Sum(sale => Math.Max(0m, sale.TotalAmount - sale.AmountPaid))
                })
                .ToList();

            dgvCustomers.DataSource = customers;
            var customerColumns = dgvCustomers.Columns;
            if (customerColumns["Id"] is { } idColumn)
                idColumn.Visible = false;
            if (customerColumns["Email"] is { } emailColumn)
                emailColumn.Visible = false;
            if (customerColumns["Address"] is { } addressColumn)
                addressColumn.Visible = false;
            if (customerColumns["TotalSpent"] is { } spentColumn)
                spentColumn.DefaultCellStyle.Format = "0.00";
            if (customerColumns["Due"] is { } dueColumn)
                dueColumn.DefaultCellStyle.Format = "0.00";

            if (selectCustomerId.HasValue)
            {
                foreach (DataGridViewRow row in dgvCustomers.Rows)
                {
                    if (row.DataBoundItem is CustomerListItem item && item.Id == selectCustomerId.Value)
                    {
                        row.Selected = true;
                        dgvCustomers.CurrentCell = row.Cells["Name"];
                        break;
                    }
                }
            }
            else
            {
                dgvCustomers.ClearSelection();
                dgvCustomers.CurrentCell = null;
            }

            if (dgvCustomers.CurrentRow?.DataBoundItem is CustomerListItem selected)
                LoadCustomerHistory(selected);
            else
            {
                dgvCustomerSales.DataSource = null;
                lblCustomerTotals.Text = "Select a customer to view purchase history and due.";
            }
        }

        private void LoadCustomerHistory(CustomerListItem customer)
        {
            using var db = new Data.AppDbContext();
            var sales = db.Sales
                .Where(sale => sale.CustomerId == customer.Id)
                .OrderByDescending(sale => sale.SaleDate)
                .ToList()
                .Select(sale => new CustomerSaleItem
                {
                    SaleId = sale.Id,
                    Date = sale.SaleDate,
                    Total = sale.TotalAmount,
                    Paid = sale.AmountPaid,
                    Due = Math.Max(0m, sale.TotalAmount - sale.AmountPaid)
                })
                .ToList();

            dgvCustomerSales.DataSource = sales;
            var saleColumns = dgvCustomerSales.Columns;
            if (saleColumns["Total"] is { } totalColumn)
                totalColumn.DefaultCellStyle.Format = "0.00";
            if (saleColumns["Paid"] is { } paidColumn)
                paidColumn.DefaultCellStyle.Format = "0.00";
            if (saleColumns["Due"] is { } dueColumn)
                dueColumn.DefaultCellStyle.Format = "0.00";
            if (saleColumns["Date"] is { } dateColumn)
                dateColumn.DefaultCellStyle.Format = "dd MMM yyyy, hh:mm tt";

            lblCustomerTotals.Text = $"{customer.Name}  ·  {customer.Purchases} purchase(s)  ·  Spent: {customer.TotalSpent:0.00}  ·  Due: {customer.Due:0.00}";
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0 ||
                dgvCustomers.CurrentRow?.DataBoundItem is not CustomerListItem customer)
                return;

            txtCustomerName.Text = customer.Name;
            txtCustomerPhone.Text = customer.Phone;
            txtCustomerEmail.Text = customer.Email;
            txtCustomerAddress.Text = customer.Address;
            btnSaveCustomer.Tag = customer.Id;
            btnSaveCustomer.Text = "Update Customer";
            LoadCustomerHistory(customer);
        }

        private void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Customer name is required.", "Customer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCustomerName.Focus();
                return;
            }

            try
            {
                int? selectedId = btnSaveCustomer.Tag is int id ? id : null;
                using (var db = new Data.AppDbContext())
                {
                    Customer customer;
                    if (selectedId.HasValue)
                    {
                        customer = db.Customers.Find(selectedId.Value)!;
                        if (customer == null)
                        {
                            MessageBox.Show("This customer no longer exists.");
                            ClearCustomerFields();
                            RefreshCustomers();
                            return;
                        }
                    }
                    else
                    {
                        customer = new Customer();
                        db.Customers.Add(customer);
                    }

                    customer.Name = txtCustomerName.Text.Trim();
                    customer.Phone = txtCustomerPhone.Text.Trim();
                    customer.Email = txtCustomerEmail.Text.Trim();
                    customer.Address = txtCustomerAddress.Text.Trim();
                    db.SaveChanges();
                    selectedId = customer.Id;
                }

                ClearCustomerFields();
                RefreshCustomers(selectedId);
                MessageBox.Show("Customer saved.", "Customer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save customer. Error: {ex.Message}", "Customer", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearCustomer_Click(object sender, EventArgs e)
        {
            ClearCustomerFields();
            dgvCustomers.ClearSelection();
            dgvCustomerSales.DataSource = null;
            lblCustomerTotals.Text = "Select a customer to view purchase history and due.";
        }

        private void ClearCustomerFields()
        {
            txtCustomerName.Clear();
            txtCustomerPhone.Clear();
            txtCustomerEmail.Clear();
            txtCustomerAddress.Clear();
            btnSaveCustomer.Tag = null;
            btnSaveCustomer.Text = "Save Customer";
        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow?.DataBoundItem is not CustomerListItem customer)
            {
                MessageBox.Show("Select a customer first.");
                return;
            }

            using var db = new Data.AppDbContext();
            var savedCustomer = db.Customers.Include(item => item.Sales).FirstOrDefault(item => item.Id == customer.Id);
            if (savedCustomer == null)
            {
                RefreshCustomers();
                return;
            }
            if (savedCustomer.Sales.Count > 0)
            {
                MessageBox.Show("This customer has purchase history, so the record cannot be deleted. You can update the contact details instead.", "Customer history", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var answer = MessageBox.Show($"Delete {savedCustomer.Name}?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
                return;

            db.Customers.Remove(savedCustomer);
            db.SaveChanges();
            ClearCustomerFields();
            RefreshCustomers();
        }

        private void btnBack_Click(object sender, EventArgs e) => Close();

        private sealed class CustomerListItem
        {
            public int Id { get; init; }
            public string Name { get; init; } = string.Empty;
            public string Phone { get; init; } = string.Empty;
            public string Email { get; init; } = string.Empty;
            public string Address { get; init; } = string.Empty;
            public int Purchases { get; init; }
            public decimal TotalSpent { get; init; }
            public decimal Due { get; init; }
        }

        private sealed class CustomerSaleItem
        {
            public int SaleId { get; init; }
            public DateTime Date { get; init; }
            public decimal Total { get; init; }
            public decimal Paid { get; init; }
            public decimal Due { get; init; }
        }
    }
}
