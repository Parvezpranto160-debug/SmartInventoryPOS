namespace SmartInventoryPOS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsLoggedIn)
                {
                    Application.Run(new MainForm());
                }
            }
        }
    }
}