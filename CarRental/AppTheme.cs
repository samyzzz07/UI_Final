using System.Drawing;
using System.Windows.Forms;

namespace CarRental;

public static class AppTheme
{
    public static Color Sidebar => Color.FromArgb(45, 27, 105); // Deep purple
    public static Color SidebarText => Color.FromArgb(237, 233, 254); // Light lavender
    public static Color SidebarMuted => Color.FromArgb(167, 139, 250); // Muted purple
    public static Color SidebarActive => Color.FromArgb(253, 186, 116); // Coral warm
    public static Color SidebarActiveBg => Color.FromArgb(50, 30, 80); // Slightly lighter purple
    public static Color Accent => Color.FromArgb(216, 90, 48); // Coral
    public static Color AccentHover => Color.FromArgb(153, 60, 29); // Dark coral
    public static Color ContentBg => Color.FromArgb(248, 247, 255); // Off-white purple tint
    public static Color CardBg => Color.White;
    public static Color CardBorder => Color.FromArgb(221, 214, 254); // Light purple border
    public static Color TextPrimary => Color.FromArgb(30, 27, 75); // Dark purple-black
    public static Color TextSecondary => Color.FromArgb(107, 114, 128); // Gray
    public static Color TextMuted => Color.FromArgb(156, 163, 175); // Light gray
    public static Color PurpleLight => Color.FromArgb(238, 237, 254); // Very light purple
    public static Color PurpleMid => Color.FromArgb(124, 58, 237); // Bright purple
    public static Color BadgeGreenBg => Color.FromArgb(209, 250, 229);
    public static Color BadgeGreenText => Color.FromArgb(6, 95, 70);
    public static Color BadgeAmberBg => Color.FromArgb(254, 243, 199);
    public static Color BadgeAmberText => Color.FromArgb(146, 64, 14);
    public static Color BadgeRedBg => Color.FromArgb(254, 226, 226);
    public static Color BadgeRedText => Color.FromArgb(153, 27, 27);
    public static Color BadgePurpleBg => Color.FromArgb(237, 233, 254);
    public static Color BadgePurpleText => Color.FromArgb(91, 33, 182);

    public static void StyleDataGridView(DataGridView dgv)
    {
        dgv.BackgroundColor = CardBg;
        dgv.BorderStyle = BorderStyle.None;
        dgv.GridColor = CardBorder;
        dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
        dgv.DefaultCellStyle.ForeColor = TextPrimary;
        dgv.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        dgv.ColumnHeadersDefaultCellStyle.BackColor = PurpleLight;
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = PurpleMid;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.ColumnHeadersHeight = 34;
        dgv.RowTemplate.Height = 36;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.ReadOnly = true;
    }

    public static void StyleActionButton(Button btn, bool enabled = true)
    {
        btn.BackColor = enabled ? Accent : Color.FromArgb(200, 200, 200);
        btn.ForeColor = Color.White;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btn.Height = 36;
        btn.Cursor = enabled ? Cursors.Hand : Cursors.Default;
        btn.Enabled = enabled;
        btn.FlatAppearance.MouseOverBackColor = enabled ? AccentHover : Color.FromArgb(180, 180, 180);
    }
}
