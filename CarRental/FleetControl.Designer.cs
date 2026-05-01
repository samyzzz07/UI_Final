using System.Drawing;
using System.Windows.Forms;

namespace CarRental;

partial class FleetControl
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlTopBar;
    private Label lblTitle;
    private Button btnAddVehicle;
    private Panel pnlSearch;
    private TextBox txtSearch;
    private ComboBox cmbStatus;
    private ComboBox cmbType;
    private Button btnSearch;
    private Panel pnlContent;
    private Panel pnlGrid;
    private DataGridView dgvCars;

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
        this.btnAddVehicle = new Button();
        this.lblTitle = new Label();
        this.pnlSearch = new Panel();
        this.btnSearch = new Button();
        this.cmbType = new ComboBox();
        this.cmbStatus = new ComboBox();
        this.txtSearch = new TextBox();
        this.pnlContent = new Panel();
        this.pnlGrid = new Panel();
        this.dgvCars = new DataGridView();
        this.pnlTopBar.SuspendLayout();
        this.pnlSearch.SuspendLayout();
        this.pnlContent.SuspendLayout();
        this.pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).BeginInit();
        this.SuspendLayout();
        // 
        // pnlTopBar
        // 
        this.pnlTopBar.BackColor = Color.White;
        this.pnlTopBar.Controls.Add(this.btnAddVehicle);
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
        this.lblTitle.Size = new Size(124, 28);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Fleet / Cars";
        // 
        // btnAddVehicle
        // 
        this.btnAddVehicle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnAddVehicle.BackColor = AppTheme.Accent;
        this.btnAddVehicle.FlatAppearance.BorderSize = 0;
        this.btnAddVehicle.FlatStyle = FlatStyle.Flat;
        this.btnAddVehicle.ForeColor = Color.White;
        this.btnAddVehicle.Location = new Point(846, 12);
        this.btnAddVehicle.Name = "btnAddVehicle";
        this.btnAddVehicle.Size = new Size(110, 32);
        this.btnAddVehicle.TabIndex = 1;
        this.btnAddVehicle.Text = "+ Add Vehicle";
        this.btnAddVehicle.UseVisualStyleBackColor = false;
        this.btnAddVehicle.Click += new System.EventHandler(this.btnAddVehicle_Click);
        // 
        // pnlSearch
        // 
        this.pnlSearch.BackColor = AppTheme.ContentBg;
        this.pnlSearch.Controls.Add(this.btnSearch);
        this.pnlSearch.Controls.Add(this.cmbType);
        this.pnlSearch.Controls.Add(this.cmbStatus);
        this.pnlSearch.Controls.Add(this.txtSearch);
        this.pnlSearch.Dock = DockStyle.Top;
        this.pnlSearch.Location = new Point(0, 55);
        this.pnlSearch.Name = "pnlSearch";
        this.pnlSearch.Padding = new Padding(14, 8, 14, 8);
        this.pnlSearch.Size = new Size(965, 48);
        this.pnlSearch.TabIndex = 1;
        // 
        // txtSearch
        // 
        this.txtSearch.BorderStyle = BorderStyle.FixedSingle;
        this.txtSearch.Location = new Point(14, 11);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Search model, plate, type...";
        this.txtSearch.Size = new Size(220, 23);
        this.txtSearch.TabIndex = 0;
        // 
        // cmbStatus
        // 
        this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbStatus.FormattingEnabled = true;
        this.cmbStatus.Items.AddRange(new object[] { "All Status", "Available", "Rented", "Maintenance" });
        this.cmbStatus.Location = new Point(246, 10);
        this.cmbStatus.Name = "cmbStatus";
        this.cmbStatus.Size = new Size(120, 23);
        this.cmbStatus.TabIndex = 1;
        // 
        // cmbType
        // 
        this.cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbType.FormattingEnabled = true;
        this.cmbType.Items.AddRange(new object[] { "All Types", "Sedan", "SUV", "Luxury" });
        this.cmbType.Location = new Point(378, 10);
        this.cmbType.Name = "cmbType";
        this.cmbType.Size = new Size(110, 23);
        this.cmbType.TabIndex = 2;
        // 
        // btnSearch
        // 
        this.btnSearch.BackColor = AppTheme.Accent;
        this.btnSearch.FlatAppearance.BorderSize = 0;
        this.btnSearch.FlatStyle = FlatStyle.Flat;
        this.btnSearch.ForeColor = Color.White;
        this.btnSearch.Location = new Point(500, 8);
        this.btnSearch.Name = "btnSearch";
        this.btnSearch.Size = new Size(78, 28);
        this.btnSearch.TabIndex = 3;
        this.btnSearch.Text = "Search";
        this.btnSearch.UseVisualStyleBackColor = false;
        this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
        // 
        // pnlContent
        // 
        this.pnlContent.BackColor = AppTheme.ContentBg;
        this.pnlContent.Controls.Add(this.pnlGrid);
        this.pnlContent.Dock = DockStyle.Fill;
        this.pnlContent.Location = new Point(0, 103);
        this.pnlContent.Name = "pnlContent";
        this.pnlContent.Padding = new Padding(14, 4, 14, 14);
        this.pnlContent.Size = new Size(965, 577);
        this.pnlContent.TabIndex = 2;
        // 
        // pnlGrid
        // 
        this.pnlGrid.BackColor = Color.White;
        this.pnlGrid.BorderStyle = BorderStyle.FixedSingle;
        this.pnlGrid.Controls.Add(this.dgvCars);
        this.pnlGrid.Dock = DockStyle.Fill;
        this.pnlGrid.Location = new Point(14, 4);
        this.pnlGrid.Name = "pnlGrid";
        this.pnlGrid.Size = new Size(937, 559);
        this.pnlGrid.TabIndex = 0;
        // 
        // dgvCars
        // 
        this.dgvCars.Dock = DockStyle.Fill;
        this.dgvCars.Location = new Point(0, 0);
        this.dgvCars.Name = "dgvCars";
        this.dgvCars.Size = new Size(935, 557);
        this.dgvCars.TabIndex = 0;
        this.dgvCars.CellClick += new DataGridViewCellEventHandler(this.dgvCars_CellClick);
        // 
        // FleetControl
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = AppTheme.ContentBg;
        this.Controls.Add(this.pnlContent);
        this.Controls.Add(this.pnlSearch);
        this.Controls.Add(this.pnlTopBar);
        this.Name = "FleetControl";
        this.Size = new Size(965, 680);
        this.pnlTopBar.ResumeLayout(false);
        this.pnlTopBar.PerformLayout();
        this.pnlSearch.ResumeLayout(false);
        this.pnlSearch.PerformLayout();
        this.pnlContent.ResumeLayout(false);
        this.pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).EndInit();
        this.ResumeLayout(false);

        AppTheme.StyleDataGridView(this.dgvCars);
    }
}
