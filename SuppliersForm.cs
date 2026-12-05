using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    [Feature("Suppliers", 50)]
    public partial class SuppliersForm : Form
    {
        public SuppliersForm()
        {
            InitializeComponent();
            AppTheme.Apply(this, "Suppliers", "Keep supplier contact information in one place");
            AppTheme.AddCard(this, "pnlSupplierDetails", 24, 126, 350, 590, "Supplier details");
            AppTheme.AddCard(this, "pnlSupplierList", 396, 126, 760, 590, "Supplier directory");
            AppTheme.Set(txtSupplierName, 50, 180, 285, 22);
            AppTheme.Set(txtSupplierNameBox, 50, 204, 285, 34);
            AppTheme.Set(label1, 50, 254, 285, 22);
            AppTheme.Set(txtSupplierPhone, 50, 278, 285, 34);
            AppTheme.Set(lebel1, 50, 328, 285, 22);
            AppTheme.Set(txtSupplierEmailBox, 50, 352, 285, 34);
            AppTheme.Set(Lebel2, 50, 402, 285, 22);
            AppTheme.Set(txtSupplierAddressBox, 50, 426, 285, 34);
            AppTheme.Set(btnSaveSupplier, 50, 484, 285, 42);
            AppTheme.Set(btnBack, 50, 650, 110, 38);
            AppTheme.Set(dgvSuppliers, 420, 174, 712, 505);
        }

        private void SuppliersForm_Load(object sender, EventArgs e)
        {
            using (var db = new SmartInventoryPOS.Data.AppDbContext())
            {
                dgvSuppliers.DataSource = db.Suppliers.ToList();
                dgvSuppliers.ReadOnly = true;
                dgvSuppliers.AllowUserToAddRows = false;
                dgvSuppliers.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
                SetSupplierColumn("Id", "ID");
                SetSupplierColumn("Name", "Supplier");
                SetSupplierColumn("Phone", "Phone");
                SetSupplierColumn("Email", "Email");
                SetSupplierColumn("Address", "Address");
            }
        }

        private void SetSupplierColumn(string columnName, string header)
        {
            if (dgvSuppliers.Columns[columnName] is { } column)
                column.HeaderText = header;
        }

        private void btnSaveSupplier_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSupplierNameBox.Text))
            {
                MessageBox.Show("Supplier name is required.");
                return;
            }

            try
            {
                using (var db = new SmartInventoryPOS.Data.AppDbContext())
                {
                    var supplier = new SmartInventoryPOS.Models.Supplier
                    {
                        Name = txtSupplierNameBox.Text.Trim(),
                        Phone = txtSupplierPhone.Text.Trim(),
                        Email = txtSupplierEmailBox.Text.Trim(),
                        Address = txtSupplierAddressBox.Text.Trim()
                    };

                    db.Suppliers.Add(supplier);
                    db.SaveChanges();

                    dgvSuppliers.DataSource = db.Suppliers.ToList();
                }

                txtSupplierNameBox.Clear();
                txtSupplierPhone.Clear();
                txtSupplierEmailBox.Clear();
                txtSupplierAddressBox.Clear();

                MessageBox.Show("Supplier saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save supplier. Error: {ex.Message}");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
