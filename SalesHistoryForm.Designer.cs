namespace SmartInventoryPOS
{
    partial class SalesHistoryForm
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
            dgvSalesHistory = new DataGridView();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSalesHistory).BeginInit();
            SuspendLayout();
            // 
            // dgvSalesHistory
            // 
            dgvSalesHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSalesHistory.Location = new Point(301, 12);
            dgvSalesHistory.Name = "dgvSalesHistory";
            dgvSalesHistory.Size = new Size(413, 321);
            dgvSalesHistory.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(75, 180);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(135, 23);
            btnBack.TabIndex = 1;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // SalesHistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(dgvSalesHistory);
            Name = "SalesHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SalesHistoryForm";
            Load += SalesHistoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSalesHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvSalesHistory;
        private Button btnBack;
    }
}