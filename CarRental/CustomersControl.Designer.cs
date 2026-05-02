using System.Drawing;
using System.Windows.Forms;

namespace CarRental;

partial class CustomersControl
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlTopBar;
    private Label lblTitle;
    private Button btnAddCustomer;
    private Panel pnlSearch;
    private TextBox txtSearch;
    private Button btnSearch;
    private Panel pnlContent;
    private Panel pnlGrid;
    private DataGridView dgvCustomers;
    private Button btnEdit;
    private Button btnDelete;
    private Panel pnlActions;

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
        btnAddCustomer = new Button();
        lblTitle = new Label();
        pnlSearch = new Panel();
        btnSearch = new Button();
        txtSearch = new TextBox();
        pnlContent = new Panel();
        pnlGrid = new Panel();
        dgvCustomers = new DataGridView();
        pnlActions = new Panel();
        btnEdit = new Button();
        btnDelete = new Button();
        pnlTopBar.SuspendLayout();
        pnlSearch.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlGrid.SuspendLayout();
        pnlActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
        SuspendLayout();
        // 
        // pnlTopBar
        // 
        pnlTopBar.BackColor = Color.White;
        pnlTopBar.Controls.Add(btnAddCustomer);
        pnlTopBar.Controls.Add(lblTitle);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Margin = new Padding(3, 4, 3, 4);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Size = new Size(1103, 73);
        pnlTopBar.TabIndex = 0;
        // 
        // btnAddCustomer
        // 
        btnAddCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAddCustomer.BackColor = Color.FromArgb(216, 90, 48);
        btnAddCustomer.FlatAppearance.BorderSize = 0;
        btnAddCustomer.FlatStyle = FlatStyle.Flat;
        btnAddCustomer.ForeColor = Color.White;
        btnAddCustomer.Location = new Point(955, 16);
        btnAddCustomer.Margin = new Padding(3, 4, 3, 4);
        btnAddCustomer.Name = "btnAddCustomer";
        btnAddCustomer.Size = new Size(137, 43);
        btnAddCustomer.TabIndex = 1;
        btnAddCustomer.Text = "+ Add Customer";
        btnAddCustomer.UseVisualStyleBackColor = false;
        btnAddCustomer.Click += btnAddCustomer_Click;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 27, 75);
        lblTitle.Location = new Point(21, 19);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(140, 35);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Customers";
        // 
        // pnlSearch
        // 
        pnlSearch.BackColor = Color.FromArgb(248, 247, 255);
        pnlSearch.Controls.Add(btnSearch);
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
        btnSearch.Location = new Point(327, 11);
        btnSearch.Margin = new Padding(3, 4, 3, 4);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(89, 37);
        btnSearch.TabIndex = 1;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = false;
        btnSearch.Click += btnSearch_Click;
        // 
        // txtSearch
        // 
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.Location = new Point(16, 15);
        txtSearch.Margin = new Padding(3, 4, 3, 4);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search name, email, SSN...";
        txtSearch.Size = new Size(297, 27);
        txtSearch.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(248, 247, 255);
        pnlContent.Controls.Add(pnlGrid);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 137);
        pnlContent.Margin = new Padding(3, 4, 3, 4);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(16, 5, 16, 19);
        pnlContent.Size = new Size(1103, 770);
        pnlContent.TabIndex = 2;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.White;
        pnlGrid.Controls.Add(dgvCustomers);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(16, 5);
        pnlGrid.Margin = new Padding(3, 4, 3, 4);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Size = new Size(1071, 746);
        pnlGrid.TabIndex = 0;
        // 
        // dgvCustomers
        // 
        dgvCustomers.ColumnHeadersHeight = 29;
        dgvCustomers.Dock = DockStyle.Fill;
        dgvCustomers.Location = new Point(0, 0);
        dgvCustomers.Margin = new Padding(3, 4, 3, 4);
        dgvCustomers.Name = "dgvCustomers";
        dgvCustomers.RowHeadersWidth = 51;
        dgvCustomers.Size = new Size(1071, 687);
        dgvCustomers.TabIndex = 0;
        dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
        // 
        // pnlActions
        // 
        pnlActions.BackColor = Color.White;
        pnlActions.Controls.Add(btnDelete);
        pnlActions.Controls.Add(btnEdit);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.Location = new Point(0, 687);
        pnlActions.Name = "pnlActions";
        pnlActions.Padding = new Padding(8);
        pnlActions.Size = new Size(1071, 59);
        pnlActions.TabIndex = 1;
        // 
        // btnEdit
        // 
        btnEdit.BackColor = Color.FromArgb(216, 90, 48);
        btnEdit.Enabled = false;
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(153, 60, 29);
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(8, 8);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(100, 43);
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
        btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(153, 60, 29);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(116, 8);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(100, 43);
        btnDelete.TabIndex = 1;
        btnDelete.Text = "🗑 Delete";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // CustomersControl
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 247, 255);
        Controls.Add(pnlContent);
        Controls.Add(pnlSearch);
        Controls.Add(pnlTopBar);
        Margin = new Padding(3, 4, 3, 4);
        Name = "CustomersControl";
        Size = new Size(1103, 907);
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        pnlSearch.ResumeLayout(false);
        pnlSearch.PerformLayout();
        pnlContent.ResumeLayout(false);
        pnlGrid.ResumeLayout(false);
        pnlActions.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
        ResumeLayout(false);

        pnlContent.Controls.Add(pnlActions);
        AppTheme.StyleDataGridView(dgvCustomers);
    }
}
