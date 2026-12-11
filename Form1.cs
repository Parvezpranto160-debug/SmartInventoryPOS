namespace SmartInventoryPOS
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {

            this.Hide();

            using (var productScreen = new ProductsForm())
            {
                productScreen.ShowDialog();
            }

            this.Show();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (var salesScreen = new SalesForm())
            {
                salesScreen.ShowDialog();
            }

            this.Show();
        }

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (var historyForm = new SalesHistoryForm())
            {
                historyForm.ShowDialog();
            }

            this.Show();
        }

        private void btnPurchasesbtnPurchases_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (var purchaseForm = new PurchaseForm())
            {
                purchaseForm.ShowDialog();
            }

            this.Show();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (var suppliersForm = new SuppliersForm())
            {
                suppliersForm.ShowDialog();
            }

            this.Show();
        }
    }
}
