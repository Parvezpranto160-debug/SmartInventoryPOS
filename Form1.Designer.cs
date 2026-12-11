namespace SmartInventoryPOS
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnProducts = new Button();
            btnSales = new Button();
            btnSalesHistory = new Button();
            btnPurchasesbtnPurchases = new Button();
            btnSuppliers = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(256, 90);
            label1.Name = "label1";
            label1.Size = new Size(261, 32);
            label1.TabIndex = 0;
            label1.Text = "Smart Inventory & POS";
            // 
            // btnProducts
            // 
            btnProducts.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProducts.Location = new Point(306, 147);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(150, 37);
            btnProducts.TabIndex = 1;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnSales
            // 
            btnSales.Location = new Point(306, 199);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(150, 23);
            btnSales.TabIndex = 2;
            btnSales.Text = "Sales";
            btnSales.UseVisualStyleBackColor = true;
            btnSales.Click += btnSales_Click;
            // 
            // btnSalesHistory
            // 
            btnSalesHistory.Location = new Point(306, 238);
            btnSalesHistory.Name = "btnSalesHistory";
            btnSalesHistory.Size = new Size(150, 23);
            btnSalesHistory.TabIndex = 3;
            btnSalesHistory.Text = "Sales History";
            btnSalesHistory.UseVisualStyleBackColor = true;
            btnSalesHistory.Click += btnSalesHistory_Click;
            // 
            // btnPurchasesbtnPurchases
            // 
            btnPurchasesbtnPurchases.Location = new Point(306, 280);
            btnPurchasesbtnPurchases.Name = "btnPurchasesbtnPurchases";
            btnPurchasesbtnPurchases.Size = new Size(150, 23);
            btnPurchasesbtnPurchases.TabIndex = 4;
            btnPurchasesbtnPurchases.Text = "Purchases";
            btnPurchasesbtnPurchases.UseVisualStyleBackColor = true;
            btnPurchasesbtnPurchases.Click += btnPurchasesbtnPurchases_Click;
            // 
            // btnSuppliers
            // 
            btnSuppliers.Location = new Point(306, 328);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(150, 23);
            btnSuppliers.TabIndex = 5;
            btnSuppliers.Text = "Suppliers";
            btnSuppliers.UseVisualStyleBackColor = true;
            btnSuppliers.Click += btnSuppliers_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSuppliers);
            Controls.Add(btnPurchasesbtnPurchases);
            Controls.Add(btnSalesHistory);
            Controls.Add(btnSales);
            Controls.Add(btnProducts);
            Controls.Add(label1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Smart Inventory & POS";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnProducts;
        private Button btnSales;
        private Button btnSalesHistory;
        private Button btnPurchasesbtnPurchases;
        private Button btnSuppliers;
    }
}
