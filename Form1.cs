using System.Reflection;

namespace SmartInventoryPOS
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            AppTheme.Apply(this, "Smart Inventory & POS", "A simple workspace for products, sales and stock control");
            AppTheme.AddCard(this, "pnlMenuCard", 190, 142, 800, 560, "Choose a workspace");

            Label title = new Label();
            title.Text = "Inventory at a glance";
            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            title.ForeColor = AppTheme.Navy;
            title.Location = new Point(230, 185);
            Controls.Add(title);
            title.BringToFront();

            LoadFeatureButtons();
        }

        private void LoadFeatureButtons()
        {
            // Find every form that has a [Feature] tag
            SortedDictionary<int, Type> features = new SortedDictionary<int, Type>();

            foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
            {
                FeatureAttribute? tag = type.GetCustomAttribute<FeatureAttribute>();

                if (tag != null)
                {
                    int order = tag.Order;

                    while (features.ContainsKey(order))
                    {
                        order++;
                    }

                    features.Add(order, type);
                }
            }

            // Make one button for each feature
            int count = 0;

            foreach (Type type in features.Values)
            {
                FeatureAttribute tag = type.GetCustomAttribute<FeatureAttribute>()!;

                Button button = new Button();
                button.Name = "btnFeature" + count;
                button.Text = tag.Title;
                button.Tag = type;
                button.Size = new Size(350, 48);
                button.Location = new Point(230 + (count % 2) * 370, 250 + (count / 2) * 65);
                AppTheme.StyleControl(button);
                button.Font = new Font("Segoe UI", 11F);
                button.Click += FeatureButton_Click;
                Controls.Add(button);
                button.BringToFront();

                count++;
            }
        }

        private void FeatureButton_Click(object? sender, EventArgs e)
        {
            Button button = (Button)sender!;
            Type formType = (Type)button.Tag!;

            try
            {
                this.Hide();

                using (Form screen = (Form)Activator.CreateInstance(formType)!)
                {
                    screen.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;

                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }

                MessageBox.Show("This feature could not be opened. Error: " + message);
            }

            this.Show();
        }
    }
}