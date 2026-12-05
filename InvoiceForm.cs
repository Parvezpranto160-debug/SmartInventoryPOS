using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    public partial class InvoiceForm : Form
    {
        private readonly string _invoiceNo;
        private readonly DateTime _invoiceDate;
        private readonly string _customerName;
        private readonly List<(string ItemName, int Qty, decimal UnitPrice)> _items;
        private readonly decimal _amountPaid;

        private RichTextBox rtbReceipt = new RichTextBox();
        private Button btnSaveTxt = new Button();
        private Button btnClose = new Button();

        public InvoiceForm(
            string invoiceNo,
            DateTime invoiceDate,
            string customerName,
            IEnumerable<(string ItemName, int Qty, decimal UnitPrice)> items,
            decimal amountPaid)
        {
            _invoiceNo = string.IsNullOrWhiteSpace(invoiceNo) ? $"INV-{DateTime.Now:yyyyMMddHHmmss}" : invoiceNo;
            _invoiceDate = invoiceDate;
            _customerName = string.IsNullOrWhiteSpace(customerName) ? "Walk-in Customer" : customerName;
            _items = items?.ToList() ?? new List<(string, int, decimal)>();
            _amountPaid = Math.Max(0m, amountPaid);

            InitializeComponent();
            BuildInvoiceUI();
            RenderReceipt();
        }

        private void BuildInvoiceUI()
        {
            AppTheme.Apply(this, "Sales Invoice / Receipt", "Generated bill summary for customer transaction");
            AppTheme.AddCard(this, "pnlInvoiceCard", 40, 126, 680, 560, "Invoice details");

            rtbReceipt.Name = "rtbReceipt";
            rtbReceipt.Location = new Point(66, 174);
            rtbReceipt.Size = new Size(628, 420);
            rtbReceipt.ReadOnly = true;
            rtbReceipt.Font = new Font("Consolas", 10.5F);
            rtbReceipt.BackColor = Color.White;
            rtbReceipt.ForeColor = Color.Black;
            AppTheme.StyleControl(rtbReceipt);
            Controls.Add(rtbReceipt);
            rtbReceipt.BringToFront();

            btnSaveTxt.Name = "btnSaveTxt";
            btnSaveTxt.Text = "Save Receipt (.txt)";
            btnSaveTxt.Size = new Size(190, 40);
            btnSaveTxt.Location = new Point(66, 612);
            AppTheme.StyleControl(btnSaveTxt);
            btnSaveTxt.Click += BtnSaveTxt_Click;
            Controls.Add(btnSaveTxt);
            btnSaveTxt.BringToFront();

            btnClose.Name = "btnClose";
            btnClose.Text = "Close";
            btnClose.Size = new Size(130, 40);
            btnClose.Location = new Point(272, 612);
            AppTheme.StyleControl(btnClose);
            btnClose.Click += (s, e) => this.Close();
            Controls.Add(btnClose);
            btnClose.BringToFront();
        }

        private void RenderReceipt()
        {
            decimal subtotal = _items.Sum(i => i.Qty * i.UnitPrice);
            decimal total = subtotal;
            decimal due = Math.Max(0m, total - _amountPaid);
            decimal change = Math.Max(0m, _amountPaid - total);

            var sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine("               SMART INVENTORY & POS SYSTEM");
            sb.AppendLine("                   CUSTOMER INVOICE / BILL");
            sb.AppendLine("============================================================");
            sb.AppendLine($"Invoice No : {_invoiceNo}");
            sb.AppendLine($"Date       : {_invoiceDate:dd-MMM-yyyy hh:mm tt}");
            sb.AppendLine($"Customer   : {_customerName}");
            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,-24} {1,6} {2,12} {3,14}", "Item", "Qty", "Price", "Line Total"));
            sb.AppendLine("------------------------------------------------------------");

            foreach (var item in _items)
            {
                decimal lineTotal = item.Qty * item.UnitPrice;
                string name = item.ItemName.Length > 23 ? item.ItemName.Substring(0, 23) : item.ItemName;
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                    "{0,-24} {1,6} {2,12:0.00} {3,14:0.00}",
                    name, item.Qty, item.UnitPrice, lineTotal));
            }

            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,-43} {1,14:0.00}", "Subtotal:", subtotal));
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,-43} {1,14:0.00}", "Grand Total:", total));
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,-43} {1,14:0.00}", "Amount Paid:", _amountPaid));
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,-43} {1,14:0.00}", "Due Amount:", due));
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,-43} {1,14:0.00}", "Change Return:", change));
            sb.AppendLine("============================================================");
            sb.AppendLine("          Thank you for shopping with us!");
            sb.AppendLine("============================================================");

            rtbReceipt.Text = sb.ToString();
        }

        private void BtnSaveTxt_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Text Receipt (*.txt)|*.txt",
                FileName = $"{_invoiceNo}.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                System.IO.File.WriteAllText(sfd.FileName, rtbReceipt.Text, Encoding.UTF8);
                MessageBox.Show("Receipt saved successfully!", "Invoice",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}