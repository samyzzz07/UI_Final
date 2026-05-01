using System.Drawing;
using System.Windows.Forms;

namespace CarRental;

partial class ReturnsControl
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlTopBar;
    private Label lblTitle;
    private Label lblSubtitle;
    private Panel pnlContent;
    private Panel pnlCards;
    private DataGridView dgvReturns;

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
        this.lblSubtitle = new Label();
        this.lblTitle = new Label();
        this.pnlContent = new Panel();
        this.pnlCards = new Panel();
        this.dgvReturns = new DataGridView();
        this.pnlTopBar.SuspendLayout();
        this.pnlContent.SuspendLayout();
        this.pnlCards.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvReturns)).BeginInit();
        this.SuspendLayout();
        // 
        // pnlTopBar
        // 
        this.pnlTopBar.BackColor = Color.White;
        this.pnlTopBar.Controls.Add(this.lblSubtitle);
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
        this.lblTitle.Location = new Point(18, 10);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(160, 28);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Process Returns";
        // 
        // lblSubtitle
        // 
        this.lblSubtitle.AutoSize = true;
        this.lblSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblSubtitle.ForeColor = AppTheme.PurpleMid;
        this.lblSubtitle.Location = new Point(18, 34);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new Size(93, 15);
        this.lblSubtitle.TabIndex = 1;
        this.lblSubtitle.Text = "Pending returns";
        // 
        // pnlContent
        // 
        this.pnlContent.BackColor = AppTheme.ContentBg;
        this.pnlContent.Controls.Add(this.pnlCards);
        this.pnlContent.Dock = DockStyle.Fill;
        this.pnlContent.Location = new Point(0, 55);
        this.pnlContent.Name = "pnlContent";
        this.pnlContent.Padding = new Padding(14);
        this.pnlContent.Size = new Size(965, 625);
        this.pnlContent.TabIndex = 1;
        // 
        // pnlCards
        // 
        this.pnlCards.AutoScroll = true;
        this.pnlCards.Controls.Add(this.dgvReturns);
        this.pnlCards.Dock = DockStyle.Fill;
        this.pnlCards.Location = new Point(14, 14);
        this.pnlCards.Name = "pnlCards";
        this.pnlCards.Size = new Size(937, 597);
        this.pnlCards.TabIndex = 0;
        // 
        // dgvReturns
        // 
        this.dgvReturns.Dock = DockStyle.Fill;
        this.dgvReturns.Location = new Point(0, 0);
        this.dgvReturns.Name = "dgvReturns";
        this.dgvReturns.Size = new Size(937, 597);
        this.dgvReturns.TabIndex = 0;
        this.dgvReturns.CellClick += new DataGridViewCellEventHandler(this.dgvReturns_CellClick);
        // 
        // ReturnsControl
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = AppTheme.ContentBg;
        this.Controls.Add(this.pnlContent);
        this.Controls.Add(this.pnlTopBar);
        this.Name = "ReturnsControl";
        this.Size = new Size(965, 680);
        this.pnlTopBar.ResumeLayout(false);
        this.pnlTopBar.PerformLayout();
        this.pnlContent.ResumeLayout(false);
        this.pnlCards.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvReturns)).EndInit();
        this.ResumeLayout(false);

        AppTheme.StyleDataGridView(this.dgvReturns);
    }
}
