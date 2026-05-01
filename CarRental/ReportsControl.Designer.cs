using System.Drawing;
using System.Windows.Forms;

namespace CarRental;

partial class ReportsControl
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlTopBar;
    private Label lblTitle;
    private ComboBox cmbMonth;
    private ComboBox cmbYear;
    private Button btnExport;
    private Panel pnlTabs;
    private Button btnTabRevenue;
    private Button btnTabFleet;
    private Button btnTabOverdue;
    private Button btnTabDaily;
    private Panel pnlStats;
    private Panel pnlStat1;
    private Panel pnlStat2;
    private Panel pnlStat3;
    private Label lblStat1Val;
    private Label lblStat1Label;
    private Label lblStat2Val;
    private Label lblStat2Label;
    private Label lblStat3Val;
    private Label lblStat3Label;
    private Panel pnlGrid;
    private DataGridView dgvReport;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.pnlTopBar = new Panel();
        this.btnExport = new Button();
        this.cmbYear = new ComboBox();
        this.cmbMonth = new ComboBox();
        this.lblTitle = new Label();
        this.pnlTabs = new Panel();
        this.btnTabDaily = new Button();
        this.btnTabOverdue = new Button();
        this.btnTabFleet = new Button();
        this.btnTabRevenue = new Button();
        this.pnlStats = new Panel();
        this.pnlStat3 = new Panel();
        this.lblStat3Label = new Label();
        this.lblStat3Val = new Label();
        this.pnlStat2 = new Panel();
        this.lblStat2Label = new Label();
        this.lblStat2Val = new Label();
        this.pnlStat1 = new Panel();
        this.lblStat1Label = new Label();
        this.lblStat1Val = new Label();
        this.pnlGrid = new Panel();
        this.dgvReport = new DataGridView();
        this.pnlTopBar.SuspendLayout();
        this.pnlTabs.SuspendLayout();
        this.pnlStats.SuspendLayout();
        this.pnlStat3.SuspendLayout();
        this.pnlStat2.SuspendLayout();
        this.pnlStat1.SuspendLayout();
        this.pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
        this.SuspendLayout();
        // 
        // pnlTopBar
        // 
        this.pnlTopBar.BackColor = Color.White;
        this.pnlTopBar.Controls.Add(this.btnExport);
        this.pnlTopBar.Controls.Add(this.cmbYear);
        this.pnlTopBar.Controls.Add(this.cmbMonth);
        this.pnlTopBar.Controls.Add(this.lblTitle);
        this.pnlTopBar.Dock = DockStyle.Top;
        this.pnlTopBar.Location = new Point(0, 0);
        this.pnlTopBar.Name = "pnlTopBar";
        this.pnlTopBar.Size = new Size(965, 55);
        this.pnlTopBar.TabIndex = 0;
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
        this.lblTitle.ForeColor = AppTheme.TextPrimary;
        this.lblTitle.Location = new Point(18, 14);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(83, 28);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Reports";
        // 
        // cmbMonth
        // 
        this.cmbMonth.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.cmbMonth.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbMonth.FormattingEnabled = true;
        this.cmbMonth.Items.AddRange(new object[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" });
        this.cmbMonth.BackColor = AppTheme.CardBg;
        this.cmbMonth.ForeColor = AppTheme.TextPrimary;
        this.cmbMonth.Location = new Point(691, 16);
        this.cmbMonth.Name = "cmbMonth";
        this.cmbMonth.Size = new Size(110, 23);
        this.cmbMonth.TabIndex = 1;
        this.cmbMonth.SelectedIndexChanged += new System.EventHandler(this.cmbMonth_SelectedIndexChanged);
        // 
        // cmbYear
        // 
        this.cmbYear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.cmbYear.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbYear.FormattingEnabled = true;
        this.cmbYear.Items.AddRange(new object[] { "2024", "2025", "2026" });
        this.cmbYear.BackColor = AppTheme.CardBg;
        this.cmbYear.ForeColor = AppTheme.TextPrimary;
        this.cmbYear.Location = new Point(807, 16);
        this.cmbYear.Name = "cmbYear";
        this.cmbYear.Size = new Size(80, 23);
        this.cmbYear.TabIndex = 2;
        this.cmbYear.SelectedIndexChanged += new System.EventHandler(this.cmbYear_SelectedIndexChanged);
        // 
        // btnExport
        // 
        this.btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnExport.BackColor = AppTheme.Accent;
        this.btnExport.FlatAppearance.BorderSize = 0;
        this.btnExport.FlatStyle = FlatStyle.Flat;
        this.btnExport.ForeColor = Color.White;
        this.btnExport.Location = new Point(893, 12);
        this.btnExport.Name = "btnExport";
        this.btnExport.Size = new Size(60, 30);
        this.btnExport.TabIndex = 3;
        this.btnExport.Text = "Export CSV";
        this.btnExport.UseVisualStyleBackColor = false;
        this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
        // 
        // pnlTabs
        // 
        this.pnlTabs.BackColor = AppTheme.ContentBg;
        this.pnlTabs.Controls.Add(this.btnTabDaily);
        this.pnlTabs.Controls.Add(this.btnTabOverdue);
        this.pnlTabs.Controls.Add(this.btnTabFleet);
        this.pnlTabs.Controls.Add(this.btnTabRevenue);
        this.pnlTabs.Dock = DockStyle.Top;
        this.pnlTabs.Location = new Point(0, 55);
        this.pnlTabs.Name = "pnlTabs";
        this.pnlTabs.Size = new Size(965, 38);
        this.pnlTabs.TabIndex = 1;
        this.pnlTabs.Paint += new PaintEventHandler(this.pnlTabs_Paint);
        // 
        // btnTabRevenue
        // 
        this.btnTabRevenue.FlatAppearance.BorderSize = 0;
        this.btnTabRevenue.FlatStyle = FlatStyle.Flat;
        this.btnTabRevenue.BackColor = AppTheme.ContentBg;
        this.btnTabRevenue.ForeColor = AppTheme.TextSecondary;
        this.btnTabRevenue.Location = new Point(14, 4);
        this.btnTabRevenue.Name = "btnTabRevenue";
        this.btnTabRevenue.Size = new Size(120, 30);
        this.btnTabRevenue.TabIndex = 0;
        this.btnTabRevenue.Text = "Revenue by Type";
        this.btnTabRevenue.UseVisualStyleBackColor = true;
        this.btnTabRevenue.Click += new System.EventHandler(this.btnTabRevenue_Click);
        // 
        // btnTabFleet
        // 
        this.btnTabFleet.FlatAppearance.BorderSize = 0;
        this.btnTabFleet.FlatStyle = FlatStyle.Flat;
        this.btnTabFleet.BackColor = AppTheme.ContentBg;
        this.btnTabFleet.ForeColor = AppTheme.TextSecondary;
        this.btnTabFleet.Location = new Point(140, 4);
        this.btnTabFleet.Name = "btnTabFleet";
        this.btnTabFleet.Size = new Size(120, 30);
        this.btnTabFleet.TabIndex = 1;
        this.btnTabFleet.Text = "Fleet Utilization";
        this.btnTabFleet.UseVisualStyleBackColor = true;
        this.btnTabFleet.Click += new System.EventHandler(this.btnTabFleet_Click);
        // 
        // btnTabOverdue
        // 
        this.btnTabOverdue.FlatAppearance.BorderSize = 0;
        this.btnTabOverdue.FlatStyle = FlatStyle.Flat;
        this.btnTabOverdue.BackColor = AppTheme.ContentBg;
        this.btnTabOverdue.ForeColor = AppTheme.TextSecondary;
        this.btnTabOverdue.Location = new Point(266, 4);
        this.btnTabOverdue.Name = "btnTabOverdue";
        this.btnTabOverdue.Size = new Size(90, 30);
        this.btnTabOverdue.TabIndex = 2;
        this.btnTabOverdue.Text = "Overdue";
        this.btnTabOverdue.UseVisualStyleBackColor = true;
        this.btnTabOverdue.Click += new System.EventHandler(this.btnTabOverdue_Click);
        // 
        // btnTabDaily
        // 
        this.btnTabDaily.FlatAppearance.BorderSize = 0;
        this.btnTabDaily.FlatStyle = FlatStyle.Flat;
        this.btnTabDaily.BackColor = AppTheme.ContentBg;
        this.btnTabDaily.ForeColor = AppTheme.TextSecondary;
        this.btnTabDaily.Location = new Point(362, 4);
        this.btnTabDaily.Name = "btnTabDaily";
        this.btnTabDaily.Size = new Size(100, 30);
        this.btnTabDaily.TabIndex = 3;
        this.btnTabDaily.Text = "Daily Report";
        this.btnTabDaily.UseVisualStyleBackColor = true;
        this.btnTabDaily.Click += new System.EventHandler(this.btnTabDaily_Click);
        // 
        // pnlStats
        // 
        this.pnlStats.BackColor = AppTheme.ContentBg;
        this.pnlStats.Controls.Add(this.pnlStat3);
        this.pnlStats.Controls.Add(this.pnlStat2);
        this.pnlStats.Controls.Add(this.pnlStat1);
        this.pnlStats.Dock = DockStyle.Top;
        this.pnlStats.Location = new Point(0, 93);
        this.pnlStats.Name = "pnlStats";
        this.pnlStats.Padding = new Padding(14, 8, 14, 8);
        this.pnlStats.Size = new Size(965, 85);
        this.pnlStats.TabIndex = 2;
        // 
        // pnlStat1
        // 
        this.pnlStat1.BackColor = Color.White;
        this.pnlStat1.BorderStyle = BorderStyle.FixedSingle;
        this.pnlStat1.Controls.Add(this.lblStat1Label);
        this.pnlStat1.Controls.Add(this.lblStat1Val);
        this.pnlStat1.Location = new Point(14, 8);
        this.pnlStat1.Name = "pnlStat1";
        this.pnlStat1.Size = new Size(180, 69);
        this.pnlStat1.TabIndex = 0;
        // 
        // lblStat1Val
        // 
        this.lblStat1Val.AutoSize = true;
        this.lblStat1Val.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        this.lblStat1Val.ForeColor = AppTheme.TextPrimary;
        this.lblStat1Val.Location = new Point(12, 8);
        this.lblStat1Val.Name = "lblStat1Val";
        this.lblStat1Val.Size = new Size(28, 32);
        this.lblStat1Val.TabIndex = 0;
        this.lblStat1Val.Text = "0";
        // 
        // lblStat1Label
        // 
        this.lblStat1Label.AutoSize = true;
        this.lblStat1Label.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblStat1Label.ForeColor = AppTheme.TextSecondary;
        this.lblStat1Label.Location = new Point(12, 42);
        this.lblStat1Label.Name = "lblStat1Label";
        this.lblStat1Label.Size = new Size(27, 13);
        this.lblStat1Label.TabIndex = 1;
        this.lblStat1Label.Text = "Stat";
        // 
        // pnlStat2
        // 
        this.pnlStat2.BackColor = Color.White;
        this.pnlStat2.BorderStyle = BorderStyle.FixedSingle;
        this.pnlStat2.Controls.Add(this.lblStat2Label);
        this.pnlStat2.Controls.Add(this.lblStat2Val);
        this.pnlStat2.Location = new Point(200, 8);
        this.pnlStat2.Name = "pnlStat2";
        this.pnlStat2.Size = new Size(180, 69);
        this.pnlStat2.TabIndex = 1;
        // 
        // lblStat2Val
        // 
        this.lblStat2Val.AutoSize = true;
        this.lblStat2Val.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        this.lblStat2Val.ForeColor = AppTheme.TextPrimary;
        this.lblStat2Val.Location = new Point(12, 8);
        this.lblStat2Val.Name = "lblStat2Val";
        this.lblStat2Val.Size = new Size(28, 32);
        this.lblStat2Val.TabIndex = 0;
        this.lblStat2Val.Text = "0";
        // 
        // lblStat2Label
        // 
        this.lblStat2Label.AutoSize = true;
        this.lblStat2Label.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblStat2Label.ForeColor = AppTheme.TextSecondary;
        this.lblStat2Label.Location = new Point(12, 42);
        this.lblStat2Label.Name = "lblStat2Label";
        this.lblStat2Label.Size = new Size(27, 13);
        this.lblStat2Label.TabIndex = 1;
        this.lblStat2Label.Text = "Stat";
        // 
        // pnlStat3
        // 
        this.pnlStat3.BackColor = Color.White;
        this.pnlStat3.BorderStyle = BorderStyle.FixedSingle;
        this.pnlStat3.Controls.Add(this.lblStat3Label);
        this.pnlStat3.Controls.Add(this.lblStat3Val);
        this.pnlStat3.Location = new Point(386, 8);
        this.pnlStat3.Name = "pnlStat3";
        this.pnlStat3.Size = new Size(180, 69);
        this.pnlStat3.TabIndex = 2;
        // 
        // lblStat3Val
        // 
        this.lblStat3Val.AutoSize = true;
        this.lblStat3Val.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        this.lblStat3Val.ForeColor = AppTheme.TextPrimary;
        this.lblStat3Val.Location = new Point(12, 8);
        this.lblStat3Val.Name = "lblStat3Val";
        this.lblStat3Val.Size = new Size(28, 32);
        this.lblStat3Val.TabIndex = 0;
        this.lblStat3Val.Text = "0";
        // 
        // lblStat3Label
        // 
        this.lblStat3Label.AutoSize = true;
        this.lblStat3Label.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblStat3Label.ForeColor = AppTheme.TextSecondary;
        this.lblStat3Label.Location = new Point(12, 42);
        this.lblStat3Label.Name = "lblStat3Label";
        this.lblStat3Label.Size = new Size(27, 13);
        this.lblStat3Label.TabIndex = 1;
        this.lblStat3Label.Text = "Stat";
        // 
        // pnlGrid
        // 
        this.pnlGrid.BackColor = AppTheme.ContentBg;
        this.pnlGrid.Controls.Add(this.dgvReport);
        this.pnlGrid.Dock = DockStyle.Fill;
        this.pnlGrid.Location = new Point(0, 178);
        this.pnlGrid.Name = "pnlGrid";
        this.pnlGrid.Padding = new Padding(14, 0, 14, 14);
        this.pnlGrid.Size = new Size(965, 502);
        this.pnlGrid.TabIndex = 3;
        // 
        // dgvReport
        // 
        this.dgvReport.Dock = DockStyle.Fill;
        this.dgvReport.Location = new Point(14, 0);
        this.dgvReport.Name = "dgvReport";
        this.dgvReport.Size = new Size(937, 488);
        this.dgvReport.TabIndex = 0;
        // 
        // ReportsControl
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = AppTheme.ContentBg;
        this.Controls.Add(this.pnlGrid);
        this.Controls.Add(this.pnlStats);
        this.Controls.Add(this.pnlTabs);
        this.Controls.Add(this.pnlTopBar);
        this.Name = "ReportsControl";
        this.Size = new Size(965, 680);
        this.pnlTopBar.ResumeLayout(false);
        this.pnlTopBar.PerformLayout();
        this.pnlTabs.ResumeLayout(false);
        this.pnlStats.ResumeLayout(false);
        this.pnlStat3.ResumeLayout(false);
        this.pnlStat3.PerformLayout();
        this.pnlStat2.ResumeLayout(false);
        this.pnlStat2.PerformLayout();
        this.pnlStat1.ResumeLayout(false);
        this.pnlStat1.PerformLayout();
        this.pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
        this.ResumeLayout(false);

        AppTheme.StyleDataGridView(this.dgvReport);
    }
}
