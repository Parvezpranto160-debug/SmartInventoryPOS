namespace SmartInventoryPOS
{
    partial class SalesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbProducts = new ComboBox();
            numSaleQuantity = new NumericUpDown();
            btnAddToCart = new Button();
            dgvCart = new DataGridView();
            lblTotal = new Label();
            label1 = new Label();
            label2 = new Label();
            btnCompleteSale = new Button();
            btnBack = new Button();
            lblCustomer = new Label();
            cmbCustomers = new ComboBox();
            lblAmountPaid = new Label();
            numAmountPaid = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numSaleQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAmountPaid).BeginInit();
            SuspendLayout();
            // 
            // cmbProducts
            // 
            cmbProducts.FormattingEnabled = true;
            cmbProducts.Location = new Point(288, 112);
            cmbProducts.Name = "cmbProducts";
            cmbProducts.Size = new Size(181, 23);
            cmbProducts.TabIndex = 0;
            // 
            // numSaleQuantity
            // 
            numSaleQuantity.Location = new Point(288, 182);
            numSaleQuantity.Name = "numSaleQuantity";
            numSaleQuantity.Size = new Size(181, 23);
            numSaleQuantity.TabIndex = 1;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(319, 274);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(131, 23);
            btnAddToCart.TabIndex = 2;
            btnAddToCart.Text = "Add to Cart";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // dgvCart
            // 
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(539, 193);
            dgvCart.Name = "dgvCart";
            dgvCart.Size = new Size(240, 150);
            dgvCart.TabIndex = 3;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(627, 362);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(59, 15);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Total: 0.00";
            lblTotal.Click += lblTotal_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(219, 120);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 5;
            label1.Text = "Product";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(219, 184);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 6;
            label2.Text = "Quantity";
            // 
            // btnCompleteSale
            // 
            btnCompleteSale.Location = new Point(319, 332);
            btnCompleteSale.Name = "btnCompleteSale";
            btnCompleteSale.Size = new Size(131, 23);
            btnCompleteSale.TabIndex = 7;
            btnCompleteSale.Text = "Complete Sale";
            btnCompleteSale.UseVisualStyleBackColor = true;
            btnCompleteSale.Click += btnCompleteSale_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(67, 365);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(219, 65);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(59, 15);
            lblCustomer.TabIndex = 12;
            lblCustomer.Text = "Customer";
            // 
            // cmbCustomers
            // 
            cmbCustomers.FormattingEnabled = true;
            cmbCustomers.Location = new Point(288, 61);
            cmbCustomers.Name = "cmbCustomers";
            cmbCustomers.Size = new Size(181, 23);
            cmbCustomers.TabIndex = 9;
            // 
            // lblAmountPaid
            // 
            lblAmountPaid.AutoSize = true;
            lblAmountPaid.Location = new Point(219, 229);
            lblAmountPaid.Name = "lblAmountPaid";
            lblAmountPaid.Size = new Size(77, 15);
            lblAmountPaid.TabIndex = 11;
            lblAmountPaid.Text = "Amount paid";
            // 
            // numAmountPaid
            // 
            numAmountPaid.DecimalPlaces = 2;
            numAmountPaid.Location = new Point(288, 226);
            numAmountPaid.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numAmountPaid.Name = "numAmountPaid";
            numAmountPaid.Size = new Size(181, 23);
            numAmountPaid.TabIndex = 10;
            numAmountPaid.ThousandsSeparator = true;
            // 
            // SalesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(numAmountPaid);
            Controls.Add(lblAmountPaid);
            Controls.Add(cmbCustomers);
            Controls.Add(lblCustomer);
            Controls.Add(btnCompleteSale);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTotal);
            Controls.Add(dgvCart);
            Controls.Add(btnAddToCart);
            Controls.Add(numSaleQuantity);
            Controls.Add(cmbProducts);
            Name = "SalesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SalesForm";
            Load += SalesForm_Load;
            ((System.ComponentModel.ISupportInitialize)numSaleQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAmountPaid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbProducts;
        private NumericUpDown numSaleQuantity;
        private Button btnAddToCart;
        private DataGridView dgvCart;
        private Label lblTotal;
        private Label label1;
        private Label label2;
        private Button btnCompleteSale;
        private Button btnBack;
        private Label lblCustomer;
        private ComboBox cmbCustomers;
        private Label lblAmountPaid;
        private NumericUpDown numAmountPaid;
    }
}
