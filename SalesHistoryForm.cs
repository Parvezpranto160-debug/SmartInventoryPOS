using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace SmartInventoryPOS
{
    [Feature("Sales History", 30)]
    public partial class SalesHistoryForm : Form
    {
        public SalesHistoryForm()
        {
            InitializeComponent();
            AppTheme.Apply(this, "Sales history", "Review completed sales and payment details");
            AppTheme.AddCard(this, "pnlHistory", 24, 126, 1132, 590, "Recent transactions");
            AppTheme.Set(dgvSalesHistory, 48, 174, 1084, 505);
            AppTheme.Set(btnBack, 48, 650, 110, 38);
        }

        private void SalesHistoryForm_Load(object sender, EventArgs e)
        {
            using (var db = new SmartInventoryPOS.Data.AppDbContext())
            {
                dgvSalesHistory.DataSource = db.Sales
                    .Include(sale => sale.Customer)
                    .OrderByDescending(sale => sale.SaleDate)
                    .ToList()
                    .Select(sale => new
                    {
                        Sale = sale.Id,
                        Date = sale.SaleDate,
                        Customer = sale.Customer?.Name ?? "Walk-in",
                        Total = sale.TotalAmount,
                        Paid = sale.AmountPaid,
                        Due = Math.Max(0m, sale.TotalAmount - sale.AmountPaid)
                    })
                    .ToList();

                dgvSalesHistory.ReadOnly = true;
                dgvSalesHistory.AllowUserToAddRows = false;
                dgvSalesHistory.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
                foreach (string moneyColumn in new[] { "Total", "Paid", "Due" })
                {
                    if (dgvSalesHistory.Columns[moneyColumn] is { } column)
                        column.DefaultCellStyle.Format = "0.00";
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
