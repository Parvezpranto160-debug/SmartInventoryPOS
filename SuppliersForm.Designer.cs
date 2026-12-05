namespace SmartInventoryPOS
{
    partial class SuppliersForm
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
            btnBack = new Button();
            txtSupplierName = new Label();
            txtSupplierPhone = new TextBox();
            txtSupplierNameBox = new TextBox();
            label1 = new Label();
            lebel1 = new Label();
            txtSupplierEmailBox = new TextBox();
            txtSupplierAddressBox = new TextBox();
            Lebel2 = new Label();
            btnSaveSupplier = new Button();
            dgvSuppliers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Location = new Point(54, 388);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtSupplierName
            // 
            txtSupplierName.AutoSize = true;
            txtSupplierName.Location = new Point(172, 125);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.Size = new Size(85, 15);
            txtSupplierName.TabIndex = 1;
            txtSupplierName.Text = "Supplier Name";
            // 
            // txtSupplierPhone
            // 
            txtSupplierPhone.Location = new Point(289, 160);
            txtSupplierPhone.Name = "txtSupplierPhone";
            txtSupplierPhone.Size = new Size(100, 23);
            txtSupplierPhone.TabIndex = 2;
            // 
            // txtSupplierNameBox
            // 
            txtSupplierNameBox.Location = new Point(289, 122);
            txtSupplierNameBox.Name = "txtSupplierNameBox";
            txtSupplierNameBox.Size = new Size(100, 23);
            txtSupplierNameBox.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(185, 163);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 4;
            label1.Text = "Phone";
            // 
            // lebel1
            // 
            lebel1.AutoSize = true;
            lebel1.Location = new Point(190, 202);
            lebel1.Name = "lebel1";
            lebel1.Size = new Size(36, 15);
            lebel1.TabIndex = 5;
            lebel1.Text = "Email";
            // 
            // txtSupplierEmailBox
            // 
            txtSupplierEmailBox.Location = new Point(289, 202);
            txtSupplierEmailBox.Name = "txtSupplierEmailBox";
            txtSupplierEmailBox.Size = new Size(100, 23);
            txtSupplierEmailBox.TabIndex = 6;
            // 
            // txtSupplierAddressBox
            // 
            txtSupplierAddressBox.Location = new Point(289, 243);
            txtSupplierAddressBox.Name = "txtSupplierAddressBox";
            txtSupplierAddressBox.Size = new Size(100, 23);
            txtSupplierAddressBox.TabIndex = 7;
            // 
            // Lebel2
            // 
            Lebel2.AutoSize = true;
            Lebel2.Location = new Point(185, 251);
            Lebel2.Name = "Lebel2";
            Lebel2.Size = new Size(49, 15);
            Lebel2.TabIndex = 8;
            Lebel2.Text = "Address";
            // 
            // btnSaveSupplier
            // 
            btnSaveSupplier.Location = new Point(271, 294);
            btnSaveSupplier.Name = "btnSaveSupplier";
            btnSaveSupplier.Size = new Size(127, 23);
            btnSaveSupplier.TabIndex = 9;
            btnSaveSupplier.Text = "Save Supplier";
            btnSaveSupplier.UseVisualStyleBackColor = true;
            btnSaveSupplier.Click += btnSaveSupplier_Click;
            // 
            // dgvSuppliers
            // 
            dgvSuppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSuppliers.Location = new Point(481, 97);
            dgvSuppliers.Name = "dgvSuppliers";
            dgvSuppliers.Size = new Size(286, 280);
            dgvSuppliers.TabIndex = 10;
            // 
            // SuppliersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvSuppliers);
            Controls.Add(btnSaveSupplier);
            Controls.Add(Lebel2);
            Controls.Add(txtSupplierAddressBox);
            Controls.Add(txtSupplierEmailBox);
            Controls.Add(lebel1);
            Controls.Add(label1);
            Controls.Add(txtSupplierNameBox);
            Controls.Add(txtSupplierPhone);
            Controls.Add(txtSupplierName);
            Controls.Add(btnBack);
            Name = "SuppliersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SuppliersForm";
            Load += SuppliersForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Label txtSupplierName;
        private TextBox txtSupplierPhone;
        private TextBox txtSupplierNameBox;
        private Label label1;
        private Label lebel1;
        private TextBox txtSupplierEmailBox;
        private TextBox txtSupplierAddressBox;
        private Label Lebel2;
        private Button btnSaveSupplier;
        private DataGridView dgvSuppliers;
    }
}