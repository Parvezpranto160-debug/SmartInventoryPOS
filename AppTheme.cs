using System.Drawing;
using System.Windows.Forms;

namespace SmartInventoryPOS;

internal static class AppTheme
{
    internal static readonly Color Navy = Color.FromArgb(25, 45, 78);
    internal static readonly Color Blue = Color.FromArgb(37, 99, 235);
    internal static readonly Color Background = Color.FromArgb(243, 246, 251);
    internal static readonly Color Text = Color.FromArgb(31, 41, 55);
    internal static readonly Color Muted = Color.FromArgb(107, 114, 128);

    internal static void Apply(Form form, string title, string subtitle)
    {
        form.SuspendLayout();
        form.BackColor = Background;
        form.Font = new Font("Segoe UI", 10F);
        form.ClientSize = new Size(1180, 760);
        form.MinimumSize = new Size(1000, 680);
        form.StartPosition = FormStartPosition.CenterScreen;
        form.Text = $"{title} | Smart Inventory POS";

        foreach (Control control in form.Controls)
        {
            StyleControl(control);
        }

        var header = new Panel
        {
            Name = "pnlPageHeader",
            Dock = DockStyle.Top,
            Height = 102,
            BackColor = Navy
        };
        var titleLabel = new Label
        {
            AutoSize = true,
            Text = title,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            Location = new Point(30, 17)
        };
        var subtitleLabel = new Label
        {
            AutoSize = true,
            Text = subtitle,
            ForeColor = Color.FromArgb(210, 220, 235),
            Font = new Font("Segoe UI", 10F),
            Location = new Point(34, 62)
        };
        header.Controls.Add(titleLabel);
        header.Controls.Add(subtitleLabel);
        form.Controls.Add(header);
        header.BringToFront();
        form.ResumeLayout(true);
    }

    internal static Panel AddCard(Form form, string name, int x, int y, int width, int height, string? heading = null)
    {
        var card = new Panel
        {
            Name = name,
            Location = new Point(x, y),
            Size = new Size(width, height),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        if (!string.IsNullOrWhiteSpace(heading))
        {
            card.Controls.Add(new Label
            {
                AutoSize = true,
                Text = heading,
                ForeColor = Text,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(20, 16)
            });
        }
        form.Controls.Add(card);
        card.SendToBack();
        return card;
    }

    internal static void StyleControl(Control control)
    {
        if (control is DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 40;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 34;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            return;
        }

        if (control is Button button)
        {
            bool primary = button.Name.StartsWith("btnSave", StringComparison.OrdinalIgnoreCase)
                || button.Name.StartsWith("btnRecord", StringComparison.OrdinalIgnoreCase)
                || button.Name.StartsWith("btnComplete", StringComparison.OrdinalIgnoreCase)
                || button.Name.StartsWith("btnAdd", StringComparison.OrdinalIgnoreCase);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            button.BackColor = primary ? Blue : Color.White;
            button.ForeColor = primary ? Color.White : Text;
            button.Font = new Font("Segoe UI", 9.5F, primary ? FontStyle.Bold : FontStyle.Regular);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            return;
        }

        if (control is TextBox || control is ComboBox || control is NumericUpDown)
        {
            control.Font = new Font("Segoe UI", 10F);
            if (control is TextBox textBox) textBox.BorderStyle = BorderStyle.FixedSingle;
        }
        else if (control is Label label)
        {
            label.ForeColor = Text;
            label.Font = new Font("Segoe UI", 9.5F);
        }
    }

    internal static void Set(Control control, int x, int y, int width, int height)
    {
        control.SetBounds(x, y, width, height);
        control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
    }
}
