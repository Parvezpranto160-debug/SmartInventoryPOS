namespace SmartInventoryPOS
{
    partial class CustomersForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblName = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblAddress = new Label();
            txtCustomerName = new TextBox();
            txtCustomerPhone = new TextBox();
            txtCustomerEmail = new TextBox();
            txtCustomerAddress = new TextBox();
            btnSaveCustomer = new Button();
            btnClearCustomer = new Button();
            btnDeleteCustomer = new Button();
            btnBack = new Button();
            dgvCustomers = new DataGridView();
            lblHistoryTitle = new Label();
            lblCustomerTotals = new Label();
            dgvCustomerSales = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCustomerSales).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitle.Location = new Point(28, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(151, 41);
            lblTitle.Text = "Customers";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(32, 63);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(284, 15);
            lblSubtitle.Text = "Manage customer contacts and payment history";
            // 
            // Customer entry labels and fields
            // 
            lblName.AutoSize = true; lblName.Location = new Point(34, 119); lblName.Text = "Customer name *";
            txtCustomerName.Location = new Point(34, 140); txtCustomerName.Size = new Size(260, 25); txtCustomerName.TabIndex = 0;
            lblPhone.AutoSize = true; lblPhone.Location = new Point(34, 177); lblPhone.Text = "Phone";
            txtCustomerPhone.Location = new Point(34, 198); txtCustomerPhone.Size = new Size(260, 25); txtCustomerPhone.TabIndex = 1;
            lblEmail.AutoSize = true; lblEmail.Location = new Point(34, 235); lblEmail.Text = "Email";
            txtCustomerEmail.Location = new Point(34, 256); txtCustomerEmail.Size = new Size(260, 25); txtCustomerEmail.TabIndex = 2;
            lblAddress.AutoSize = true; lblAddress.Location = new Point(34, 293); lblAddress.Text = "Address";
            txtCustomerAddress.Location = new Point(34, 314); txtCustomerAddress.Size = new Size(260, 25); txtCustomerAddress.TabIndex = 3;
            // 
            // Buttons
            // 
            btnSaveCustomer.BackColor = Color.FromArgb(37, 99, 235);
            btnSaveCustomer.ForeColor = Color.White;
            btnSaveCustomer.FlatStyle = FlatStyle.Flat;
            btnSaveCustomer.FlatAppearance.BorderSize = 0;
            btnSaveCustomer.Location = new Point(34, 365); btnSaveCustomer.Size = new Size(126, 34); btnSaveCustomer.Text = "Save Customer"; btnSaveCustomer.TabIndex = 4; btnSaveCustomer.UseVisualStyleBackColor = false; btnSaveCustomer.Click += btnSaveCustomer_Click;
            btnClearCustomer.Location = new Point(169, 365); btnClearCustomer.Size = new Size(125, 34); btnClearCustomer.Text = "Clear"; btnClearCustomer.TabIndex = 5; btnClearCustomer.Click += btnClearCustomer_Click;
            btnDeleteCustomer.Location = new Point(34, 410); btnDeleteCustomer.Size = new Size(126, 32); btnDeleteCustomer.Text = "Delete"; btnDeleteCustomer.TabIndex = 6; btnDeleteCustomer.Click += btnDeleteCustomer_Click;
            btnBack.Location = new Point(169, 410); btnBack.Size = new Size(125, 32); btnBack.Text = "Back"; btnBack.TabIndex = 7; btnBack.Click += btnBack_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.ColumnHeadersHeight = 36;
            dgvCustomers.Location = new Point(326, 105);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Size = new Size(720, 310);
            dgvCustomers.TabIndex = 8;
            dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
            // 
            // History
            // 
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHistoryTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblHistoryTitle.Location = new Point(326, 430);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(220, 25);
            lblHistoryTitle.Text = "Sales & payment history";
            lblCustomerTotals.AutoSize = true;
            lblCustomerTotals.ForeColor = Color.FromArgb(75, 85, 99);
            lblCustomerTotals.Location = new Point(326, 460);
            lblCustomerTotals.Name = "lblCustomerTotals";
            lblCustomerTotals.Size = new Size(287, 15);
            lblCustomerTotals.Text = "Select a customer to view purchase history and due.";
            dgvCustomerSales.BackgroundColor = Color.White;
            dgvCustomerSales.BorderStyle = BorderStyle.None;
            dgvCustomerSales.ColumnHeadersHeight = 34;
            dgvCustomerSales.Location = new Point(326, 484);
            dgvCustomerSales.Name = "dgvCustomerSales";
            dgvCustomerSales.Size = new Size(720, 150);
            dgvCustomerSales.TabIndex = 9;
            // 
            // CustomersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1080, 665);
            Controls.Add(dgvCustomerSales);
            Controls.Add(lblCustomerTotals);
            Controls.Add(lblHistoryTitle);
            Controls.Add(dgvCustomers);
            Controls.Add(btnBack);
            Controls.Add(btnDeleteCustomer);
            Controls.Add(btnClearCustomer);
            Controls.Add(btnSaveCustomer);
            Controls.Add(txtCustomerAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtCustomerEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtCustomerPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtCustomerName);
            Controls.Add(lblName);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1096, 704);
            Name = "CustomersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customers | Smart Inventory & POS";
            Load += CustomersForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCustomerSales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblName;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblAddress;
        private TextBox txtCustomerName;
        private TextBox txtCustomerPhone;
        private TextBox txtCustomerEmail;
        private TextBox txtCustomerAddress;
        private Button btnSaveCustomer;
        private Button btnClearCustomer;
        private Button btnDeleteCustomer;
        private Button btnBack;
        private DataGridView dgvCustomers;
        private Label lblHistoryTitle;
        private Label lblCustomerTotals;
        private DataGridView dgvCustomerSales;
    }
}
