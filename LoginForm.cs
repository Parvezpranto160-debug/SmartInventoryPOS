using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartInventoryPOS
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername = new TextBox();
        private TextBox txtPassword = new TextBox();
        private CheckBox chkShowPassword = new CheckBox();
        private Button btnLogin = new Button();
        private Button btnExit = new Button();

        public bool IsLoggedIn { get; private set; } = false;
        public string LoggedInUser { get; private set; } = string.Empty;

        public LoginForm()
        {
            InitializeComponent();
            BuildLoginUI();
        }

        private void BuildLoginUI()
        {
            this.Text = "Smart Inventory & POS - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(520, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;

            AppTheme.Apply(this, "Sign In", "Enter your username and password to continue");
            AppTheme.AddCard(this, "pnlLoginCard", 40, 120, 425, 240, "User Login");

            Label lblUser = new Label();
            lblUser.Text = "Username";
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.Location = new Point(65, 165);
            Controls.Add(lblUser);
            lblUser.BringToFront();

            txtUsername.Name = "txtUsername";
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Size = new Size(375, 30);
            txtUsername.Location = new Point(65, 188);
            txtUsername.Text = "admin";
            Controls.Add(txtUsername);
            txtUsername.BringToFront();

            Label lblPass = new Label();
            lblPass.Text = "Password";
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPass.Location = new Point(65, 226);
            Controls.Add(lblPass);
            lblPass.BringToFront();

            txtPassword.Name = "txtPassword";
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.Size = new Size(375, 30);
            txtPassword.Location = new Point(65, 249);
            txtPassword.UseSystemPasswordChar = true;
            Controls.Add(txtPassword);
            txtPassword.BringToFront();

            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Show password";
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9.5F);
            chkShowPassword.Location = new Point(65, 286);
            chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;
            Controls.Add(chkShowPassword);
            chkShowPassword.BringToFront();

            btnLogin.Name = "btnLogin";
            btnLogin.Text = "Login";
            btnLogin.Size = new Size(180, 38);
            btnLogin.Location = new Point(65, 312);
            AppTheme.StyleControl(btnLogin);
            btnLogin.Click += BtnLogin_Click;
            Controls.Add(btnLogin);
            btnLogin.BringToFront();

            btnExit.Name = "btnExit";
            btnExit.Text = "Exit";
            btnExit.Size = new Size(180, 38);
            btnExit.Location = new Point(260, 312);
            btnExit.Font = new Font("Segoe UI", 10F);
            btnExit.Click += BtnExit_Click;
            Controls.Add(btnExit);
            btnExit.BringToFront();

            this.AcceptButton = btnLogin;
        }

        private void ChkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isValidUser =
                (username.Equals("admin", StringComparison.OrdinalIgnoreCase) && password == "1234") ||
                (username.Equals("staff", StringComparison.OrdinalIgnoreCase) && password == "1234");

            if (!isValidUser)
            {
                MessageBox.Show("Invalid username or password. Try admin / 1234", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            IsLoggedIn = true;
            LoggedInUser = username;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            IsLoggedIn = false;
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}