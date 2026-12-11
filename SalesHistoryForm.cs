using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    public partial class SalesHistoryForm : Form
    {
        public SalesHistoryForm()
        {
            InitializeComponent();
        }

        private void SalesHistoryForm_Load(object sender, EventArgs e)
        {
            using (var db = new SmartInventoryPOS.Data.AppDbContext())
            {
                dgvSalesHistory.DataSource = db.Sales
                    .OrderByDescending(s => s.SaleDate)
                    .ToList();

                dgvSalesHistory.ReadOnly = true;
                dgvSalesHistory.AllowUserToAddRows = false;
                dgvSalesHistory.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
