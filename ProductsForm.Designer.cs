namespace SmartInventoryPOS
{
    partial class ProductsForm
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
            txtProductName = new Label();
            txtSellingPrice = new Label();
            txtQuantity = new Label();
            btnSaveProduct = new Button();
            txtProductNameEntry = new TextBox();
            txtSellingPriceEntry = new TextBox();
            txtQuantityEntry = new TextBox();
            dgvProducts = new DataGridView();
            btnDeleteProduct = new Button();
            label1 = new Label();
            txtCategoryEntry = new TextBox();
            label2 = new Label();
            txtPurchasePriceEntry = new TextBox();
            label3 = new Label();
            txtMinimumStockEntry = new TextBox();
            btnEditProduct = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // txtProductName
            // 
            txtProductName.AutoSize = true;
            txtProductName.Location = new Point(158, 35);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(84, 15);
            txtProductName.TabIndex = 0;
            txtProductName.Text = "Product Name";
            // 
            // txtSellingPrice
            // 
            txtSellingPrice.AutoSize = true;
            txtSellingPrice.Location = new Point(158, 154);
            txtSellingPrice.Name = "txtSellingPrice";
            txtSellingPrice.Size = new Size(71, 15);
            txtSellingPrice.TabIndex = 1;
            txtSellingPrice.Text = "Selling Price";
            txtSellingPrice.Click += txtSellingPrice_Click;
            // 
            // txtQuantity
            // 
            txtQuantity.AutoSize = true;
            txtQuantity.Location = new Point(160, 191);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(53, 15);
            txtQuantity.TabIndex = 2;
            txtQuantity.Text = "Quantity";
            // 
            // btnSaveProduct
            // 
            btnSaveProduct.Location = new Point(208, 281);
            btnSaveProduct.Name = "btnSaveProduct";
            btnSaveProduct.Size = new Size(127, 23);
            btnSaveProduct.TabIndex = 3;
            btnSaveProduct.Text = "Save Product";
            btnSaveProduct.UseVisualStyleBackColor = true;
            btnSaveProduct.Click += btnSaveProduct_Click;
            // 
            // txtProductNameEntry
            // 
            txtProductNameEntry.Location = new Point(307, 32);
            txtProductNameEntry.Name = "txtProductNameEntry";
            txtProductNameEntry.Size = new Size(113, 23);
            txtProductNameEntry.TabIndex = 4;
            // 
            // txtSellingPriceEntry
            // 
            txtSellingPriceEntry.Location = new Point(307, 154);
            txtSellingPriceEntry.Name = "txtSellingPriceEntry";
            txtSellingPriceEntry.Size = new Size(113, 23);
            txtSellingPriceEntry.TabIndex = 5;
            // 
            // txtQuantityEntry
            // 
            txtQuantityEntry.Location = new Point(307, 191);
            txtQuantityEntry.Name = "txtQuantityEntry";
            txtQuantityEntry.Size = new Size(113, 23);
            txtQuantityEntry.TabIndex = 6;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(448, 115);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(356, 323);
            dgvProducts.TabIndex = 7;
            // 
            // btnDeleteProduct
            // 
            btnDeleteProduct.Location = new Point(208, 371);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(156, 23);
            btnDeleteProduct.TabIndex = 8;
            btnDeleteProduct.Text = "Delete Selected Product";
            btnDeleteProduct.UseVisualStyleBackColor = true;
            btnDeleteProduct.Click += btnDeleteProduct_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(158, 76);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 9;
            label1.Text = "Category";
            // 
            // txtCategoryEntry
            // 
            txtCategoryEntry.Location = new Point(307, 73);
            txtCategoryEntry.Name = "txtCategoryEntry";
            txtCategoryEntry.Size = new Size(113, 23);
            txtCategoryEntry.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(158, 115);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 11;
            label2.Text = "Purchase Price";
            // 
            // txtPurchasePriceEntry
            // 
            txtPurchasePriceEntry.Location = new Point(307, 112);
            txtPurchasePriceEntry.Name = "txtPurchasePriceEntry";
            txtPurchasePriceEntry.Size = new Size(113, 23);
            txtPurchasePriceEntry.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(160, 237);
            label3.Name = "label3";
            label3.Size = new Size(92, 15);
            label3.TabIndex = 13;
            label3.Text = "Minimum Stock";
            // 
            // txtMinimumStockEntry
            // 
            txtMinimumStockEntry.Location = new Point(307, 237);
            txtMinimumStockEntry.Name = "txtMinimumStockEntry";
            txtMinimumStockEntry.Size = new Size(113, 23);
            txtMinimumStockEntry.TabIndex = 14;
            // 
            // btnEditProduct
            // 
            btnEditProduct.Location = new Point(187, 327);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new Size(193, 23);
            btnEditProduct.TabIndex = 15;
            btnEditProduct.Text = "Edit Selected Product";
            btnEditProduct.UseVisualStyleBackColor = true;
            btnEditProduct.Click += btnEditProduct_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(57, 382);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 16;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // ProductsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnEditProduct);
            Controls.Add(txtMinimumStockEntry);
            Controls.Add(label3);
            Controls.Add(txtPurchasePriceEntry);
            Controls.Add(label2);
            Controls.Add(txtCategoryEntry);
            Controls.Add(label1);
            Controls.Add(btnDeleteProduct);
            Controls.Add(dgvProducts);
            Controls.Add(txtQuantityEntry);
            Controls.Add(txtSellingPriceEntry);
            Controls.Add(txtProductNameEntry);
            Controls.Add(btnSaveProduct);
            Controls.Add(txtQuantity);
            Controls.Add(txtSellingPrice);
            Controls.Add(txtProductName);
            Name = "ProductsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Products";
            Load += ProductsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtProductName;
        private Label txtSellingPrice;
        private Label txtQuantity;
        private Button btnSaveProduct;
        private TextBox txtProductNameEntry;
        private TextBox txtSellingPriceEntry;
        private TextBox txtQuantityEntry;
        private DataGridView dgvProducts;
        private Button btnDeleteProduct;
        private Label label1;
        private TextBox txtCategoryEntry;
        private Label label2;
        private TextBox txtPurchasePriceEntry;
        private Label label3;
        private TextBox txtMinimumStockEntry;
        private Button btnEditProduct;
        private Button btnBack;
    }
}