using System.Drawing;
using System.Windows.Forms;

namespace CarRental;

public class CustomerPaymentsControl : UserControl
{
    public CustomerPaymentsControl()
    {
        BackColor = AppTheme.ContentBg;

        var title = new Label
        {
            AutoSize = true,
            Text = "Pending Payments",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = AppTheme.TextPrimary,
            Location = new Point(32, 28)
        };

        var card = CreateCard("Open invoices and balances", "Outstanding payments can be summarized here later.", 32, 88);

        Controls.Add(title);
        Controls.Add(card);
    }

    private static Panel CreateCard(string heading, string body, int x, int y)
    {
        var panel = new Panel
        {
            BackColor = AppTheme.CardBg,
            Location = new Point(x, y),
            Size = new Size(520, 150)
        };

        var headingLabel = new Label
        {
            AutoSize = true,
            Text = heading,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = AppTheme.TextPrimary,
            Location = new Point(22, 22)
        };

        var bodyLabel = new Label
        {
            AutoSize = false,
            Text = body,
            Font = new Font("Segoe UI", 10F),
            ForeColor = AppTheme.TextSecondary,
            Location = new Point(22, 58),
            Size = new Size(460, 60)
        };

        panel.Controls.Add(headingLabel);
        panel.Controls.Add(bodyLabel);
        return panel;
    }
}