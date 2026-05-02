using System.Drawing;
using System.Windows.Forms;

namespace CarRental;

partial class RentalControl
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlTopBar;
    private Label lblTitle;
    private Label lblSubtitle;
    private Panel pnlMain;
    private Panel pnlActions;
    private Button btnSelect;
    private Panel pnlLeft;
    private Panel pnlCustomer;
    private Label lblCustomerSection;
    private Label lblSSN;
    private TextBox txtSSN;
    private Button btnLookup;
    private Label lblCustomerName;
    private TextBox txtCustomerName;
    private Label lblStartDate;
    private DateTimePicker dtpStart;
    private Label lblEndDate;
    private DateTimePicker dtpEnd;
    private Panel pnlVehicles;
    private Label lblVehiclesSection;
    private DataGridView dgvAvailable;
    private Panel pnlRight;
    private Panel pnlSummary;
    private Label lblSummaryTitle;
    private Label lblVehicleVal;
    private Label lblDurationTitle;
    private Label lblDurationVal;
    private Label lblRateTitle;
    private Label lblRateVal;
    private Label lblSubtotalTitle;
    private Label lblSubtotalVal;
    private Label lblTaxTitle;
    private Label lblTaxVal;
    private Panel pnlSeparator;
    private Label lblTotal;
    private Button btnConfirm;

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
        lblTitle = new Label();
        pnlMain = new Panel();
        pnlRight = new Panel();
        pnlSummary = new Panel();
        btnConfirm = new Button();
        lblTotal = new Label();
        pnlSeparator = new Panel();
        lblTaxVal = new Label();
        lblTaxTitle = new Label();
        lblSubtotalVal = new Label();
        lblSubtotalTitle = new Label();
        lblRateVal = new Label();
        lblRateTitle = new Label();
        lblDurationVal = new Label();
        lblDurationTitle = new Label();
        lblVehicleVal = new Label();
        lblSummaryTitle = new Label();
        pnlLeft = new Panel();
        pnlActions = new Panel();
        btnSelect = new Button();
        pnlVehicles = new Panel();
        dgvAvailable = new DataGridView();
        lblVehiclesSection = new Label();
        pnlCustomer = new Panel();
        lblEndDate = new Label();
        dtpEnd = new DateTimePicker();
        lblStartDate = new Label();
        dtpStart = new DateTimePicker();
        txtCustomerName = new TextBox();
        lblCustomerName = new Label();
        btnLookup = new Button();
        txtSSN = new TextBox();
        lblSSN = new Label();
        lblCustomerSection = new Label();
        pnlTopBar.SuspendLayout();
        pnlMain.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlSummary.SuspendLayout();
        pnlLeft.SuspendLayout();
        pnlActions.SuspendLayout();
        pnlVehicles.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAvailable).BeginInit();
        pnlCustomer.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTopBar
        // 
        pnlTopBar.BackColor = Color.White;
        pnlTopBar.Controls.Add(lblTitle);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Margin = new Padding(3, 4, 3, 4);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Size = new Size(1103, 73);
        pnlTopBar.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 27, 75);
        lblTitle.Location = new Point(16, 22);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(150, 35);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "New Rental";
        // 
        // pnlMain
        // 
        pnlMain.BackColor = Color.FromArgb(248, 247, 255);
        pnlMain.Controls.Add(pnlRight);
        pnlMain.Controls.Add(pnlLeft);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(0, 73);
        pnlMain.Margin = new Padding(3, 4, 3, 4);
        pnlMain.Name = "pnlMain";
        pnlMain.Padding = new Padding(16, 19, 16, 19);
        pnlMain.Size = new Size(1103, 834);
        pnlMain.TabIndex = 1;
        // 
        // pnlRight
        // 
        pnlRight.Controls.Add(pnlSummary);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(656, 19);
        pnlRight.Margin = new Padding(3, 4, 3, 4);
        pnlRight.Name = "pnlRight";
        pnlRight.Size = new Size(431, 796);
        pnlRight.TabIndex = 1;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = Color.FromArgb(45, 27, 105);
        pnlSummary.Controls.Add(btnConfirm);
        pnlSummary.Controls.Add(lblTotal);
        pnlSummary.Controls.Add(pnlSeparator);
        pnlSummary.Controls.Add(lblTaxVal);
        pnlSummary.Controls.Add(lblTaxTitle);
        pnlSummary.Controls.Add(lblSubtotalVal);
        pnlSummary.Controls.Add(lblSubtotalTitle);
        pnlSummary.Controls.Add(lblRateVal);
        pnlSummary.Controls.Add(lblRateTitle);
        pnlSummary.Controls.Add(lblDurationVal);
        pnlSummary.Controls.Add(lblDurationTitle);
        pnlSummary.Controls.Add(lblVehicleVal);
        pnlSummary.Controls.Add(lblSummaryTitle);
        pnlSummary.Dock = DockStyle.Top;
        pnlSummary.Location = new Point(0, 0);
        pnlSummary.Margin = new Padding(3, 4, 3, 4);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Padding = new Padding(18, 21, 18, 21);
        pnlSummary.Size = new Size(431, 396);
        pnlSummary.TabIndex = 0;
        pnlSummary.Paint += pnlSummary_Paint;
        // 
        // btnConfirm
        // 
        btnConfirm.BackColor = Color.FromArgb(216, 90, 48);
        btnConfirm.Dock = DockStyle.Bottom;
        btnConfirm.FlatAppearance.BorderSize = 0;
        btnConfirm.FlatStyle = FlatStyle.Flat;
        btnConfirm.ForeColor = Color.White;
        btnConfirm.Location = new Point(18, 339);
        btnConfirm.Margin = new Padding(3, 4, 3, 4);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(395, 36);
        btnConfirm.TabIndex = 12;
        btnConfirm.Text = "Confirm Rental";
        btnConfirm.UseVisualStyleBackColor = false;
        btnConfirm.Click += btnConfirm_Click;
        // 
        // lblTotal
        // 
        lblTotal.AutoSize = true;
        lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTotal.ForeColor = Color.FromArgb(253, 186, 116);
        lblTotal.Location = new Point(18, 280);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(42, 32);
        lblTotal.TabIndex = 11;
        lblTotal.Text = "$0";
        // 
        // pnlSeparator
        // 
        pnlSeparator.BackColor = Color.FromArgb(84, 67, 150);
        pnlSeparator.Location = new Point(18, 261);
        pnlSeparator.Margin = new Padding(3, 4, 3, 4);
        pnlSeparator.Name = "pnlSeparator";
        pnlSeparator.Size = new Size(394, 1);
        pnlSeparator.TabIndex = 10;
        // 
        // lblTaxVal
        // 
        lblTaxVal.AutoSize = true;
        lblTaxVal.ForeColor = Color.FromArgb(237, 233, 254);
        lblTaxVal.Location = new Point(343, 221);
        lblTaxVal.Name = "lblTaxVal";
        lblTaxVal.Size = new Size(25, 20);
        lblTaxVal.TabIndex = 9;
        lblTaxVal.Text = "$0";
        lblTaxVal.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblTaxTitle
        // 
        lblTaxTitle.AutoSize = true;
        lblTaxTitle.ForeColor = Color.FromArgb(167, 139, 250);
        lblTaxTitle.Location = new Point(18, 221);
        lblTaxTitle.Name = "lblTaxTitle";
        lblTaxTitle.Size = new Size(72, 20);
        lblTaxTitle.TabIndex = 8;
        lblTaxTitle.Text = "Tax (14%)";
        // 
        // lblSubtotalVal
        // 
        lblSubtotalVal.AutoSize = true;
        lblSubtotalVal.ForeColor = Color.FromArgb(237, 233, 254);
        lblSubtotalVal.Location = new Point(343, 185);
        lblSubtotalVal.Name = "lblSubtotalVal";
        lblSubtotalVal.Size = new Size(25, 20);
        lblSubtotalVal.TabIndex = 7;
        lblSubtotalVal.Text = "$0";
        lblSubtotalVal.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblSubtotalTitle
        // 
        lblSubtotalTitle.AutoSize = true;
        lblSubtotalTitle.ForeColor = Color.FromArgb(167, 139, 250);
        lblSubtotalTitle.Location = new Point(18, 185);
        lblSubtotalTitle.Name = "lblSubtotalTitle";
        lblSubtotalTitle.Size = new Size(65, 20);
        lblSubtotalTitle.TabIndex = 6;
        lblSubtotalTitle.Text = "Subtotal";
        // 
        // lblRateVal
        // 
        lblRateVal.AutoSize = true;
        lblRateVal.ForeColor = Color.FromArgb(237, 233, 254);
        lblRateVal.Location = new Point(343, 149);
        lblRateVal.Name = "lblRateVal";
        lblRateVal.Size = new Size(25, 20);
        lblRateVal.TabIndex = 5;
        lblRateVal.Text = "$0";
        lblRateVal.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblRateTitle
        // 
        lblRateTitle.AutoSize = true;
        lblRateTitle.ForeColor = Color.FromArgb(167, 139, 250);
        lblRateTitle.Location = new Point(18, 149);
        lblRateTitle.Name = "lblRateTitle";
        lblRateTitle.Size = new Size(39, 20);
        lblRateTitle.TabIndex = 4;
        lblRateTitle.Text = "Rate";
        // 
        // lblDurationVal
        // 
        lblDurationVal.AutoSize = true;
        lblDurationVal.ForeColor = Color.FromArgb(237, 233, 254);
        lblDurationVal.Location = new Point(343, 113);
        lblDurationVal.Name = "lblDurationVal";
        lblDurationVal.Size = new Size(51, 20);
        lblDurationVal.TabIndex = 3;
        lblDurationVal.Text = "0 days";
        lblDurationVal.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblDurationTitle
        // 
        lblDurationTitle.AutoSize = true;
        lblDurationTitle.ForeColor = Color.FromArgb(167, 139, 250);
        lblDurationTitle.Location = new Point(18, 113);
        lblDurationTitle.Name = "lblDurationTitle";
        lblDurationTitle.Size = new Size(67, 20);
        lblDurationTitle.TabIndex = 2;
        lblDurationTitle.Text = "Duration";
        // 
        // lblVehicleVal
        // 
        lblVehicleVal.AutoSize = true;
        lblVehicleVal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblVehicleVal.ForeColor = Color.FromArgb(253, 186, 116);
        lblVehicleVal.Location = new Point(18, 60);
        lblVehicleVal.Name = "lblVehicleVal";
        lblVehicleVal.Size = new Size(180, 25);
        lblVehicleVal.TabIndex = 1;
        lblVehicleVal.Text = "No vehicle selected";
        // 
        // lblSummaryTitle
        // 
        lblSummaryTitle.AutoSize = true;
        lblSummaryTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSummaryTitle.ForeColor = Color.FromArgb(167, 139, 250);
        lblSummaryTitle.Location = new Point(18, 21);
        lblSummaryTitle.Name = "lblSummaryTitle";
        lblSummaryTitle.Size = new Size(127, 20);
        lblSummaryTitle.TabIndex = 0;
        lblSummaryTitle.Text = "COST SUMMARY";
        // 
        // pnlLeft
        // 
        pnlLeft.Controls.Add(pnlActions);
        pnlLeft.Controls.Add(pnlVehicles);
        pnlLeft.Controls.Add(pnlCustomer);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Location = new Point(16, 19);
        pnlLeft.Margin = new Padding(3, 4, 3, 4);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(0, 0, 11, 0);
        pnlLeft.Size = new Size(640, 796);
        pnlLeft.TabIndex = 0;
        // 
        // pnlActions
        // 
        pnlActions.BackColor = Color.White;
        pnlActions.Controls.Add(btnSelect);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.Location = new Point(0, 742);
        pnlActions.Name = "pnlActions";
        pnlActions.Padding = new Padding(8);
        pnlActions.Size = new Size(629, 54);
        pnlActions.TabIndex = 2;
        // 
        // btnSelect
        // 
        btnSelect.BackColor = Color.FromArgb(216, 90, 48);
        btnSelect.Enabled = false;
        btnSelect.FlatStyle = FlatStyle.Flat;
        btnSelect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSelect.ForeColor = Color.White;
        btnSelect.Location = new Point(8, 0);
        btnSelect.Name = "btnSelect";
        btnSelect.Size = new Size(150, 44);
        btnSelect.TabIndex = 0;
        btnSelect.Text = "✓ Select Vehicle";
        btnSelect.UseVisualStyleBackColor = false;
        btnSelect.Click += btnSelect_Click;
        // 
        // pnlVehicles
        // 
        pnlVehicles.BackColor = Color.White;
        pnlVehicles.BorderStyle = BorderStyle.FixedSingle;
        pnlVehicles.Controls.Add(dgvAvailable);
        pnlVehicles.Controls.Add(lblVehiclesSection);
        pnlVehicles.Dock = DockStyle.Fill;
        pnlVehicles.Location = new Point(0, 173);
        pnlVehicles.Margin = new Padding(3, 4, 3, 4);
        pnlVehicles.Name = "pnlVehicles";
        pnlVehicles.Padding = new Padding(16, 19, 16, 19);
        pnlVehicles.Size = new Size(629, 623);
        pnlVehicles.TabIndex = 1;
        // 
        // dgvAvailable
        // 
        dgvAvailable.ColumnHeadersHeight = 29;
        dgvAvailable.Location = new Point(16, 47);
        dgvAvailable.Margin = new Padding(3, 4, 3, 4);
        dgvAvailable.Name = "dgvAvailable";
        dgvAvailable.RowHeadersWidth = 51;
        dgvAvailable.Size = new Size(595, 514);
        dgvAvailable.TabIndex = 1;
        dgvAvailable.CellClick += dgvAvailable_CellClick;
        // 
        // lblVehiclesSection
        // 
        lblVehiclesSection.AutoSize = true;
        lblVehiclesSection.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblVehiclesSection.ForeColor = Color.FromArgb(124, 58, 237);
        lblVehiclesSection.Location = new Point(16, 13);
        lblVehiclesSection.Name = "lblVehiclesSection";
        lblVehiclesSection.Size = new Size(113, 19);
        lblVehiclesSection.TabIndex = 0;
        lblVehiclesSection.Text = "SELECT VEHICLE";
        // 
        // pnlCustomer
        // 
        pnlCustomer.BackColor = Color.White;
        pnlCustomer.BorderStyle = BorderStyle.FixedSingle;
        pnlCustomer.Controls.Add(lblEndDate);
        pnlCustomer.Controls.Add(dtpEnd);
        pnlCustomer.Controls.Add(lblStartDate);
        pnlCustomer.Controls.Add(dtpStart);
        pnlCustomer.Controls.Add(txtCustomerName);
        pnlCustomer.Controls.Add(lblCustomerName);
        pnlCustomer.Controls.Add(btnLookup);
        pnlCustomer.Controls.Add(txtSSN);
        pnlCustomer.Controls.Add(lblSSN);
        pnlCustomer.Controls.Add(lblCustomerSection);
        pnlCustomer.Dock = DockStyle.Top;
        pnlCustomer.Location = new Point(0, 0);
        pnlCustomer.Margin = new Padding(3, 4, 3, 4);
        pnlCustomer.Name = "pnlCustomer";
        pnlCustomer.Padding = new Padding(16, 19, 16, 19);
        pnlCustomer.Size = new Size(629, 173);
        pnlCustomer.TabIndex = 0;
        // 
        // lblEndDate
        // 
        lblEndDate.AutoSize = true;
        lblEndDate.Font = new Font("Segoe UI", 9F);
        lblEndDate.ForeColor = Color.FromArgb(107, 114, 128);
        lblEndDate.Location = new Point(197, 112);
        lblEndDate.Name = "lblEndDate";
        lblEndDate.Size = new Size(70, 20);
        lblEndDate.TabIndex = 8;
        lblEndDate.Text = "End Date";
        // 
        // dtpEnd
        // 
        dtpEnd.Format = DateTimePickerFormat.Short;
        dtpEnd.Location = new Point(197, 136);
        dtpEnd.Margin = new Padding(3, 4, 3, 4);
        dtpEnd.Name = "dtpEnd";
        dtpEnd.Size = new Size(171, 27);
        dtpEnd.TabIndex = 9;
        dtpEnd.ValueChanged += dtpEnd_ValueChanged;
        // 
        // lblStartDate
        // 
        lblStartDate.AutoSize = true;
        lblStartDate.Font = new Font("Segoe UI", 9F);
        lblStartDate.ForeColor = Color.FromArgb(107, 114, 128);
        lblStartDate.Location = new Point(16, 112);
        lblStartDate.Name = "lblStartDate";
        lblStartDate.Size = new Size(76, 20);
        lblStartDate.TabIndex = 6;
        lblStartDate.Text = "Start Date";
        // 
        // dtpStart
        // 
        dtpStart.Format = DateTimePickerFormat.Short;
        dtpStart.Location = new Point(16, 136);
        dtpStart.Margin = new Padding(3, 4, 3, 4);
        dtpStart.Name = "dtpStart";
        dtpStart.Size = new Size(171, 27);
        dtpStart.TabIndex = 7;
        dtpStart.ValueChanged += dtpStart_ValueChanged;
        // 
        // txtCustomerName
        // 
        txtCustomerName.BackColor = Color.FromArgb(238, 237, 254);
        txtCustomerName.BorderStyle = BorderStyle.FixedSingle;
        txtCustomerName.Location = new Point(281, 67);
        txtCustomerName.Margin = new Padding(3, 4, 3, 4);
        txtCustomerName.Name = "txtCustomerName";
        txtCustomerName.ReadOnly = true;
        txtCustomerName.Size = new Size(308, 27);
        txtCustomerName.TabIndex = 5;
        // 
        // lblCustomerName
        // 
        lblCustomerName.AutoSize = true;
        lblCustomerName.Font = new Font("Segoe UI", 9F);
        lblCustomerName.ForeColor = Color.FromArgb(107, 114, 128);
        lblCustomerName.Location = new Point(281, 43);
        lblCustomerName.Name = "lblCustomerName";
        lblCustomerName.Size = new Size(76, 20);
        lblCustomerName.TabIndex = 4;
        lblCustomerName.Text = "Full Name";
        // 
        // btnLookup
        // 
        btnLookup.BackColor = Color.FromArgb(216, 90, 48);
        btnLookup.FlatAppearance.BorderSize = 0;
        btnLookup.FlatStyle = FlatStyle.Flat;
        btnLookup.ForeColor = Color.White;
        btnLookup.Location = new Point(197, 65);
        btnLookup.Margin = new Padding(3, 4, 3, 4);
        btnLookup.Name = "btnLookup";
        btnLookup.Size = new Size(69, 33);
        btnLookup.TabIndex = 3;
        btnLookup.Text = "Find";
        btnLookup.UseVisualStyleBackColor = false;
        btnLookup.Click += btnLookup_Click;
        // 
        // txtSSN
        // 
        txtSSN.BorderStyle = BorderStyle.FixedSingle;
        txtSSN.Location = new Point(16, 67);
        txtSSN.Margin = new Padding(3, 4, 3, 4);
        txtSSN.Name = "txtSSN";
        txtSSN.Size = new Size(171, 27);
        txtSSN.TabIndex = 2;
        // 
        // lblSSN
        // 
        lblSSN.AutoSize = true;
        lblSSN.Font = new Font("Segoe UI", 9F);
        lblSSN.ForeColor = Color.FromArgb(107, 114, 128);
        lblSSN.Location = new Point(16, 43);
        lblSSN.Name = "lblSSN";
        lblSSN.Size = new Size(36, 20);
        lblSSN.TabIndex = 1;
        lblSSN.Text = "SSN";
        // 
        // lblCustomerSection
        // 
        lblCustomerSection.AutoSize = true;
        lblCustomerSection.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblCustomerSection.ForeColor = Color.FromArgb(124, 58, 237);
        lblCustomerSection.Location = new Point(16, 13);
        lblCustomerSection.Name = "lblCustomerSection";
        lblCustomerSection.Size = new Size(83, 19);
        lblCustomerSection.TabIndex = 0;
        lblCustomerSection.Text = "CUSTOMER";
        // 
        // RentalControl
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 247, 255);
        Controls.Add(pnlMain);
        Controls.Add(pnlTopBar);
        Margin = new Padding(3, 4, 3, 4);
        Name = "RentalControl";
        Size = new Size(1103, 907);
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        pnlMain.ResumeLayout(false);
        pnlRight.ResumeLayout(false);
        pnlSummary.ResumeLayout(false);
        pnlSummary.PerformLayout();
        pnlLeft.ResumeLayout(false);
        pnlActions.ResumeLayout(false);
        pnlVehicles.ResumeLayout(false);
        pnlVehicles.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAvailable).EndInit();
        pnlCustomer.ResumeLayout(false);
        pnlCustomer.PerformLayout();
        ResumeLayout(false);
    }
}
