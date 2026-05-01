using System.Drawing;
using System.Windows.Forms;

namespace CarRental;

partial class SuppliersControl
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlTopBar;
    private Label lblTitle;
    private Button btnAddSupplier;
    private Panel pnlContent;
    private Panel pnlGrid;
    private DataGridView dgvSuppliers;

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
        this.btnAddSupplier = new Button();
        this.lblTitle = new Label();
        this.pnlContent = new Panel();
        this.pnlGrid = new Panel();
        this.dgvSuppliers = new DataGridView();
        this.pnlTopBar.SuspendLayout();
        this.pnlContent.SuspendLayout();
        this.pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
        this.SuspendLayout();
        // 
        // pnlTopBar
        // 
        this.pnlTopBar.BackColor = Color.White;
        this.pnlTopBar.Controls.Add(this.btnAddSupplier);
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
        this.lblTitle.Size = new Size(105, 28);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Suppliers";
        // 
        // btnAddSupplier
        // 
        this.btnAddSupplier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnAddSupplier.BackColor = AppTheme.Accent;
        this.btnAddSupplier.FlatAppearance.BorderSize = 0;
        this.btnAddSupplier.FlatStyle = FlatStyle.Flat;
        this.btnAddSupplier.ForeColor = Color.White;
        this.btnAddSupplier.Location = new Point(836, 12);
        this.btnAddSupplier.Name = "btnAddSupplier";
        this.btnAddSupplier.Size = new Size(120, 32);
        this.btnAddSupplier.TabIndex = 1;
        this.btnAddSupplier.Text = "+ Add Supplier";
        this.btnAddSupplier.UseVisualStyleBackColor = false;
        this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);
        // 
        // pnlContent
        // 
        this.pnlContent.BackColor = AppTheme.ContentBg;
        this.pnlContent.Controls.Add(this.pnlGrid);
        this.pnlContent.Dock = DockStyle.Fill;
        this.pnlContent.Location = new Point(0, 55);
        this.pnlContent.Name = "pnlContent";
        this.pnlContent.Padding = new Padding(14);
        this.pnlContent.Size = new Size(965, 625);
        this.pnlContent.TabIndex = 1;
        // 
        // pnlGrid
        // 
        this.pnlGrid.BackColor = Color.White;
        this.pnlGrid.BorderStyle = BorderStyle.FixedSingle;
        this.pnlGrid.Controls.Add(this.dgvSuppliers);
        this.pnlGrid.Dock = DockStyle.Fill;
        this.pnlGrid.Location = new Point(14, 14);
        this.pnlGrid.Name = "pnlGrid";
        this.pnlGrid.Size = new Size(937, 597);
        this.pnlGrid.TabIndex = 0;
        // 
        // dgvSuppliers
        // 
        this.dgvSuppliers.Dock = DockStyle.Fill;
        this.dgvSuppliers.Location = new Point(0, 0);
        this.dgvSuppliers.Name = "dgvSuppliers";
        this.dgvSuppliers.Size = new Size(935, 595);
        this.dgvSuppliers.TabIndex = 0;
        this.dgvSuppliers.CellClick += new DataGridViewCellEventHandler(this.dgvSuppliers_CellClick);
        // 
        // SuppliersControl
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = AppTheme.ContentBg;
        this.Controls.Add(this.pnlContent);
        this.Controls.Add(this.pnlTopBar);
        this.Name = "SuppliersControl";
        this.Size = new Size(965, 680);
        this.pnlTopBar.ResumeLayout(false);
        this.pnlTopBar.PerformLayout();
        this.pnlContent.ResumeLayout(false);
        this.pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
        this.ResumeLayout(false);

        AppTheme.StyleDataGridView(this.dgvSuppliers);
    }
}
