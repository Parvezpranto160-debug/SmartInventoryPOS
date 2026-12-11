namespace SmartInventoryPOS
{
    partial class PurchaseForm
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
            numPurchaseQuantity = new NumericUpDown();
            txtUnitCost = new TextBox();
            btnRecordPurchase = new Button();
            dgvPurchases = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnBack = new Button();
            cmbSuppliers = new ComboBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)numPurchaseQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPurchases).BeginInit();
            SuspendLayout();
            // 
            // cmbProducts
            // 
            cmbProducts.FormattingEnabled = true;
            cmbProducts.Location = new Point(68, 78);
            cmbProducts.Name = "cmbProducts";
            cmbProducts.Size = new Size(121, 23);
            cmbProducts.TabIndex = 0;
            // 
            // numPurchaseQuantity
            // 
            numPurchaseQuantity.Location = new Point(69, 171);
            numPurchaseQuantity.Name = "numPurchaseQuantity";
            numPurchaseQuantity.Size = new Size(120, 23);
            numPurchaseQuantity.TabIndex = 1;
            // 
            // txtUnitCost
            // 
            txtUnitCost.Location = new Point(69, 213);
            txtUnitCost.Name = "txtUnitCost";
            txtUnitCost.Size = new Size(126, 23);
            txtUnitCost.TabIndex = 2;
            // 
            // btnRecordPurchase
            // 
            btnRecordPurchase.Location = new Point(54, 285);
            btnRecordPurchase.Name = "btnRecordPurchase";
            btnRecordPurchase.Size = new Size(141, 23);
            btnRecordPurchase.TabIndex = 3;
            btnRecordPurchase.Text = "Record Purchase";
            btnRecordPurchase.UseVisualStyleBackColor = true;
            btnRecordPurchase.Click += btnRecordPurchase_Click;
            // 
            // dgvPurchases
            // 
            dgvPurchases.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPurchases.Location = new Point(235, 61);
            dgvPurchases.Name = "dgvPurchases";
            dgvPurchases.Size = new Size(553, 363);
            dgvPurchases.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 86);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 5;
            label1.Text = "Product";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 173);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 6;
            label2.Text = "Quantity";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 221);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 7;
            label3.Text = "Unit Cost";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(456, 23);
            label4.Name = "label4";
            label4.Size = new Size(96, 15);
            label4.TabIndex = 8;
            label4.Text = "Purchase History";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(79, 340);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // cmbSuppliers
            // 
            cmbSuppliers.FormattingEnabled = true;
            cmbSuppliers.Location = new Point(68, 131);
            cmbSuppliers.Name = "cmbSuppliers";
            cmbSuppliers.Size = new Size(121, 23);
            cmbSuppliers.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 139);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 11;
            label5.Text = "Supplier";
            // 
            // PurchaseForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(cmbSuppliers);
            Controls.Add(btnBack);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvPurchases);
            Controls.Add(btnRecordPurchase);
            Controls.Add(txtUnitCost);
            Controls.Add(numPurchaseQuantity);
            Controls.Add(cmbProducts);
            Name = "PurchaseForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PurchaseForm";
            Load += PurchaseForm_Load;
            ((System.ComponentModel.ISupportInitialize)numPurchaseQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPurchases).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbProducts;
        private NumericUpDown numPurchaseQuantity;
        private TextBox txtUnitCost;
        private Button btnRecordPurchase;
        private DataGridView dgvPurchases;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnBack;
        private ComboBox cmbSuppliers;
        private Label label5;
    }
}