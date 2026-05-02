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
    private Panel pnlActions;
    private Button btnEdit;
    private Button btnDelete;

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
        pnlTopBar = new Panel();
        btnAddVehicle = new Button();
        lblTitle = new Label();
        pnlSearch = new Panel();
        btnSearch = new Button();
        cmbType = new ComboBox();
        cmbStatus = new ComboBox();
        txtSearch = new TextBox();
        pnlContent = new Panel();
        pnlActions = new Panel();
        btnEdit = new Button();
        btnDelete = new Button();
        pnlGrid = new Panel();
        dgvCars = new DataGridView();
        pnlTopBar.SuspendLayout();
        pnlSearch.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlActions.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCars).BeginInit();
        SuspendLayout();
        // 
        // pnlTopBar
        // 
        pnlTopBar.BackColor = Color.White;
        pnlTopBar.Controls.Add(btnAddVehicle);
        pnlTopBar.Controls.Add(lblTitle);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Margin = new Padding(3, 4, 3, 4);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Size = new Size(1103, 73);
        pnlTopBar.TabIndex = 0;
        // 
        // btnAddVehicle
        // 
        btnAddVehicle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAddVehicle.BackColor = Color.FromArgb(216, 90, 48);
        btnAddVehicle.FlatAppearance.BorderSize = 0;
        btnAddVehicle.FlatStyle = FlatStyle.Flat;
        btnAddVehicle.ForeColor = Color.White;
        btnAddVehicle.Location = new Point(967, 16);
        btnAddVehicle.Margin = new Padding(3, 4, 3, 4);
        btnAddVehicle.Name = "btnAddVehicle";
        btnAddVehicle.Size = new Size(126, 43);
        btnAddVehicle.TabIndex = 1;
        btnAddVehicle.Text = "+ Add Vehicle";
        btnAddVehicle.UseVisualStyleBackColor = false;
        btnAddVehicle.Click += btnAddVehicle_Click;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 27, 75);
        lblTitle.Location = new Point(21, 19);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(148, 35);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Fleet / Cars";
        // 
        // pnlSearch
        // 
        pnlSearch.BackColor = Color.FromArgb(248, 247, 255);
        pnlSearch.Controls.Add(btnSearch);
        pnlSearch.Controls.Add(cmbType);
        pnlSearch.Controls.Add(cmbStatus);
        pnlSearch.Controls.Add(txtSearch);
        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Location = new Point(0, 73);
        pnlSearch.Margin = new Padding(3, 4, 3, 4);
        pnlSearch.Name = "pnlSearch";
        pnlSearch.Padding = new Padding(16, 11, 16, 11);
        pnlSearch.Size = new Size(1103, 64);
        pnlSearch.TabIndex = 1;
        // 
        // btnSearch
        // 
        btnSearch.BackColor = Color.FromArgb(216, 90, 48);
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(571, 11);
        btnSearch.Margin = new Padding(3, 4, 3, 4);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(89, 37);
        btnSearch.TabIndex = 3;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = false;
        btnSearch.Click += btnSearch_Click;
        // 
        // cmbType
        // 
        cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbType.FormattingEnabled = true;
        cmbType.Items.AddRange(new object[] { "All Types", "Sedan", "SUV", "Luxury" });
        cmbType.Location = new Point(432, 13);
        cmbType.Margin = new Padding(3, 4, 3, 4);
        cmbType.Name = "cmbType";
        cmbType.Size = new Size(125, 28);
        cmbType.TabIndex = 2;
        // 
        // cmbStatus
        // 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.FormattingEnabled = true;
        cmbStatus.Items.AddRange(new object[] { "All Status", "Available", "Rented", "Maintenance" });
        cmbStatus.Location = new Point(281, 13);
        cmbStatus.Margin = new Padding(3, 4, 3, 4);
        cmbStatus.Name = "cmbStatus";
        cmbStatus.Size = new Size(137, 28);
        cmbStatus.TabIndex = 1;
        // 
        // txtSearch
        // 
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.Location = new Point(16, 15);
        txtSearch.Margin = new Padding(3, 4, 3, 4);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search model, plate, type...";
        txtSearch.Size = new Size(251, 27);
        txtSearch.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(248, 247, 255);
        pnlContent.Controls.Add(pnlActions);
        pnlContent.Controls.Add(pnlGrid);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 137);
        pnlContent.Margin = new Padding(3, 4, 3, 4);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(16, 5, 16, 19);
        pnlContent.Size = new Size(1103, 770);
        pnlContent.TabIndex = 2;
        // 
        // pnlActions
        // 
        pnlActions.BackColor = Color.White;
        pnlActions.Controls.Add(btnEdit);
        pnlActions.Controls.Add(btnDelete);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.Location = new Point(16, 684);
        pnlActions.Margin = new Padding(3, 4, 3, 4);
        pnlActions.Name = "pnlActions";
        pnlActions.Padding = new Padding(9, 11, 9, 11);
        pnlActions.Size = new Size(1071, 67);
        pnlActions.TabIndex = 0;
        // 
        // btnEdit
        // 
        btnEdit.BackColor = Color.FromArgb(216, 90, 48);
        btnEdit.Enabled = false;
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(9, 11);
        btnEdit.Margin = new Padding(3, 4, 3, 4);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(114, 48);
        btnEdit.TabIndex = 0;
        btnEdit.Text = "✏ Edit";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(216, 90, 48);
        btnDelete.Enabled = false;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(133, 11);
        btnDelete.Margin = new Padding(3, 4, 3, 4);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(114, 48);
        btnDelete.TabIndex = 1;
        btnDelete.Text = "🗑 Delete";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.White;
        pnlGrid.BorderStyle = BorderStyle.FixedSingle;
        pnlGrid.Controls.Add(dgvCars);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(16, 5);
        pnlGrid.Margin = new Padding(3, 4, 3, 4);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Size = new Size(1071, 746);
        pnlGrid.TabIndex = 0;
        // 
        // dgvCars
        // 
        dgvCars.ColumnHeadersHeight = 29;
        dgvCars.Dock = DockStyle.Fill;
        dgvCars.Location = new Point(0, 0);
        dgvCars.Margin = new Padding(3, 4, 3, 4);
        dgvCars.Name = "dgvCars";
        dgvCars.RowHeadersWidth = 51;
        dgvCars.Size = new Size(1069, 744);
        dgvCars.TabIndex = 0;
        dgvCars.SelectionChanged += dgvCars_SelectionChanged;
        // 
        // FleetControl
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 247, 255);
        Controls.Add(pnlContent);
        Controls.Add(pnlSearch);
        Controls.Add(pnlTopBar);
        Margin = new Padding(3, 4, 3, 4);
        Name = "FleetControl";
        Size = new Size(1103, 907);
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        pnlSearch.ResumeLayout(false);
        pnlSearch.PerformLayout();
        pnlContent.ResumeLayout(false);
        pnlActions.ResumeLayout(false);
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCars).EndInit();
        ResumeLayout(false);
    }
}
