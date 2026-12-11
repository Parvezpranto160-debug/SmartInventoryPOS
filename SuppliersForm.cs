using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    public partial class SuppliersForm : Form
    {
        public SuppliersForm()
        {
            InitializeComponent();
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
            }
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
