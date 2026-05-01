using System.Drawing;
using System.Windows.Forms;

namespace CarRental;

partial class DashboardControl
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlTopBar;
    private Label lblPageTitle;
    private Label lblPageSub;
    private Panel pnlKPI;
    private Panel pnlCard1;
    private Panel pnlCard2;
    private Panel pnlCard3;
    private Panel pnlCard4;
    private Panel pnlCard1Accent;
    private Panel pnlCard2Accent;
    private Panel pnlCard3Accent;
    private Panel pnlCard4Accent;
    private Label lblFleetTitle;
    private Label lblFleet;
    private Label lblFleetDelta;
    private Label lblAvailableTitle;
    private Label lblAvailable;
    private Label lblAvailableDelta;
    private Label lblRentalsTitle;
    private Label lblActiveRentals;
    private Label lblRentalsDelta;
    private Label lblRevenueTitle;
    private Label lblRevenue;
    private Label lblRevenueDelta;
    private Panel pnlMain;
    private Panel pnlLeft;
    private Panel pnlRight;
    private Label lblRecentTitle;
    private DataGridView dgvRecent;
    private Panel pnlFleetStatus;
    private Label lblFleetStatusTitle;
    private DataGridView dgvFleetStatus;
    private Panel pnlTopVehicles;
    private Label lblTopVehiclesTitle;
    private Panel pnlBars;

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
        lblPageSub = new Label();
        lblPageTitle = new Label();
        pnlKPI = new Panel();
        pnlCard4 = new Panel();
        lblRevenueDelta = new Label();
        lblRevenue = new Label();
        lblRevenueTitle = new Label();
        pnlCard4Accent = new Panel();
        pnlCard3 = new Panel();
        lblRentalsDelta = new Label();
        lblActiveRentals = new Label();
        lblRentalsTitle = new Label();
        pnlCard3Accent = new Panel();
        pnlCard2 = new Panel();
        lblAvailableDelta = new Label();
        lblAvailable = new Label();
        lblAvailableTitle = new Label();
        pnlCard2Accent = new Panel();
        pnlCard1 = new Panel();
        lblFleetDelta = new Label();
        lblFleet = new Label();
        lblFleetTitle = new Label();
        pnlCard1Accent = new Panel();
        pnlMain = new Panel();
        pnlRight = new Panel();
        pnlTopVehicles = new Panel();
        pnlBars = new Panel();
        lblTopVehiclesTitle = new Label();
        pnlFleetStatus = new Panel();
        dgvFleetStatus = new DataGridView();
        lblFleetStatusTitle = new Label();
        pnlLeft = new Panel();
        dgvRecent = new DataGridView();
        lblRecentTitle = new Label();
        pnlTopBar.SuspendLayout();
        pnlKPI.SuspendLayout();
        pnlCard4.SuspendLayout();
        pnlCard3.SuspendLayout();
        pnlCard2.SuspendLayout();
        pnlCard1.SuspendLayout();
        pnlMain.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlTopVehicles.SuspendLayout();
        pnlFleetStatus.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFleetStatus).BeginInit();
        pnlLeft.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
        SuspendLayout();
        // 
        // pnlTopBar
        // 
        pnlTopBar.BackColor = Color.White;
        pnlTopBar.Controls.Add(lblPageSub);
        pnlTopBar.Controls.Add(lblPageTitle);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Margin = new Padding(3, 4, 3, 4);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Size = new Size(1103, 73);
        pnlTopBar.TabIndex = 0;
        // 
        // lblPageSub
        // 
        lblPageSub.AutoSize = true;
        lblPageSub.Font = new Font("Segoe UI", 9F);
        lblPageSub.ForeColor = Color.FromArgb(124, 58, 237);
        lblPageSub.Location = new Point(21, 45);
        lblPageSub.Name = "lblPageSub";
        lblPageSub.Size = new Size(159, 20);
        lblPageSub.TabIndex = 1;
        lblPageSub.Text = "Spring 2026 · Live data";
        // 
        // lblPageTitle
        // 
        lblPageTitle.AutoSize = true;
        lblPageTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblPageTitle.ForeColor = Color.FromArgb(30, 27, 75);
        lblPageTitle.Location = new Point(21, 10);
        lblPageTitle.Name = "lblPageTitle";
        lblPageTitle.Size = new Size(141, 35);
        lblPageTitle.TabIndex = 0;
        lblPageTitle.Text = "Dashboard";
        // 
        // pnlKPI
        // 
        pnlKPI.BackColor = Color.FromArgb(248, 247, 255);
        pnlKPI.Controls.Add(pnlCard4);
        pnlKPI.Controls.Add(pnlCard3);
        pnlKPI.Controls.Add(pnlCard2);
        pnlKPI.Controls.Add(pnlCard1);
        pnlKPI.Dock = DockStyle.Top;
        pnlKPI.Location = new Point(0, 73);
        pnlKPI.Margin = new Padding(3, 4, 3, 4);
        pnlKPI.Name = "pnlKPI";
        pnlKPI.Padding = new Padding(16, 13, 16, 13);
        pnlKPI.Size = new Size(1103, 140);
        pnlKPI.TabIndex = 1;
        // 
        // pnlCard4
        // 
        pnlCard4.BackColor = Color.White;
        pnlCard4.BorderStyle = BorderStyle.FixedSingle;
        pnlCard4.Controls.Add(lblRevenueDelta);
        pnlCard4.Controls.Add(lblRevenue);
        pnlCard4.Controls.Add(lblRevenueTitle);
        pnlCard4.Controls.Add(pnlCard4Accent);
        pnlCard4.Location = new Point(589, 13);
        pnlCard4.Margin = new Padding(3, 4, 3, 4);
        pnlCard4.Name = "pnlCard4";
        pnlCard4.Size = new Size(177, 103);
        pnlCard4.TabIndex = 3;
        // 
        // lblRevenueDelta
        // 
        lblRevenueDelta.AutoSize = true;
        lblRevenueDelta.Font = new Font("Segoe UI", 8F);
        lblRevenueDelta.ForeColor = Color.FromArgb(107, 114, 128);
        lblRevenueDelta.Location = new Point(14, 75);
        lblRevenueDelta.Name = "lblRevenueDelta";
        lblRevenueDelta.Size = new Size(17, 19);
        lblRevenueDelta.TabIndex = 3;
        lblRevenueDelta.Text = "0";
        // 
        // lblRevenue
        // 
        lblRevenue.AutoSize = true;
        lblRevenue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblRevenue.ForeColor = Color.FromArgb(30, 27, 75);
        lblRevenue.Location = new Point(14, 35);
        lblRevenue.Name = "lblRevenue";
        lblRevenue.Size = new Size(40, 46);
        lblRevenue.TabIndex = 2;
        lblRevenue.Text = "0";
        // 
        // lblRevenueTitle
        // 
        lblRevenueTitle.AutoSize = true;
        lblRevenueTitle.Font = new Font("Segoe UI", 7F);
        lblRevenueTitle.ForeColor = Color.FromArgb(156, 163, 175);
        lblRevenueTitle.Location = new Point(14, 11);
        lblRevenueTitle.Name = "lblRevenueTitle";
        lblRevenueTitle.Size = new Size(116, 15);
        lblRevenueTitle.TabIndex = 1;
        lblRevenueTitle.Text = "MONTHLY REVENUE";
        // 
        // pnlCard4Accent
        // 
        pnlCard4Accent.BackColor = Color.FromArgb(146, 64, 14);
        pnlCard4Accent.Location = new Point(0, 0);
        pnlCard4Accent.Margin = new Padding(3, 4, 3, 4);
        pnlCard4Accent.Name = "pnlCard4Accent";
        pnlCard4Accent.Size = new Size(3, 104);
        pnlCard4Accent.TabIndex = 0;
        // 
        // pnlCard3
        // 
        pnlCard3.BackColor = Color.White;
        pnlCard3.BorderStyle = BorderStyle.FixedSingle;
        pnlCard3.Controls.Add(lblRentalsDelta);
        pnlCard3.Controls.Add(lblActiveRentals);
        pnlCard3.Controls.Add(lblRentalsTitle);
        pnlCard3.Controls.Add(pnlCard3Accent);
        pnlCard3.Location = new Point(398, 13);
        pnlCard3.Margin = new Padding(3, 4, 3, 4);
        pnlCard3.Name = "pnlCard3";
        pnlCard3.Size = new Size(177, 103);
        pnlCard3.TabIndex = 2;
        // 
        // lblRentalsDelta
        // 
        lblRentalsDelta.AutoSize = true;
        lblRentalsDelta.Font = new Font("Segoe UI", 8F);
        lblRentalsDelta.ForeColor = Color.FromArgb(107, 114, 128);
        lblRentalsDelta.Location = new Point(14, 75);
        lblRentalsDelta.Name = "lblRentalsDelta";
        lblRentalsDelta.Size = new Size(17, 19);
        lblRentalsDelta.TabIndex = 3;
        lblRentalsDelta.Text = "0";
        // 
        // lblActiveRentals
        // 
        lblActiveRentals.AutoSize = true;
        lblActiveRentals.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblActiveRentals.ForeColor = Color.FromArgb(30, 27, 75);
        lblActiveRentals.Location = new Point(14, 35);
        lblActiveRentals.Name = "lblActiveRentals";
        lblActiveRentals.Size = new Size(40, 46);
        lblActiveRentals.TabIndex = 2;
        lblActiveRentals.Text = "0";
        // 
        // lblRentalsTitle
        // 
        lblRentalsTitle.AutoSize = true;
        lblRentalsTitle.Font = new Font("Segoe UI", 7F);
        lblRentalsTitle.ForeColor = Color.FromArgb(156, 163, 175);
        lblRentalsTitle.Location = new Point(14, 11);
        lblRentalsTitle.Name = "lblRentalsTitle";
        lblRentalsTitle.Size = new Size(97, 15);
        lblRentalsTitle.TabIndex = 1;
        lblRentalsTitle.Text = "ACTIVE RENTALS";
        // 
        // pnlCard3Accent
        // 
        pnlCard3Accent.BackColor = Color.FromArgb(124, 58, 237);
        pnlCard3Accent.Location = new Point(0, 0);
        pnlCard3Accent.Margin = new Padding(3, 4, 3, 4);
        pnlCard3Accent.Name = "pnlCard3Accent";
        pnlCard3Accent.Size = new Size(3, 104);
        pnlCard3Accent.TabIndex = 0;
        // 
        // pnlCard2
        // 
        pnlCard2.BackColor = Color.White;
        pnlCard2.BorderStyle = BorderStyle.FixedSingle;
        pnlCard2.Controls.Add(lblAvailableDelta);
        pnlCard2.Controls.Add(lblAvailable);
        pnlCard2.Controls.Add(lblAvailableTitle);
        pnlCard2.Controls.Add(pnlCard2Accent);
        pnlCard2.Location = new Point(207, 13);
        pnlCard2.Margin = new Padding(3, 4, 3, 4);
        pnlCard2.Name = "pnlCard2";
        pnlCard2.Size = new Size(177, 103);
        pnlCard2.TabIndex = 1;
        // 
        // lblAvailableDelta
        // 
        lblAvailableDelta.AutoSize = true;
        lblAvailableDelta.Font = new Font("Segoe UI", 8F);
        lblAvailableDelta.ForeColor = Color.FromArgb(107, 114, 128);
        lblAvailableDelta.Location = new Point(14, 75);
        lblAvailableDelta.Name = "lblAvailableDelta";
        lblAvailableDelta.Size = new Size(17, 19);
        lblAvailableDelta.TabIndex = 3;
        lblAvailableDelta.Text = "0";
        // 
        // lblAvailable
        // 
        lblAvailable.AutoSize = true;
        lblAvailable.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblAvailable.ForeColor = Color.FromArgb(30, 27, 75);
        lblAvailable.Location = new Point(14, 35);
        lblAvailable.Name = "lblAvailable";
        lblAvailable.Size = new Size(40, 46);
        lblAvailable.TabIndex = 2;
        lblAvailable.Text = "0";
        // 
        // lblAvailableTitle
        // 
        lblAvailableTitle.AutoSize = true;
        lblAvailableTitle.Font = new Font("Segoe UI", 7F);
        lblAvailableTitle.ForeColor = Color.FromArgb(156, 163, 175);
        lblAvailableTitle.Location = new Point(14, 11);
        lblAvailableTitle.Name = "lblAvailableTitle";
        lblAvailableTitle.Size = new Size(64, 15);
        lblAvailableTitle.TabIndex = 1;
        lblAvailableTitle.Text = "AVAILABLE";
        // 
        // pnlCard2Accent
        // 
        pnlCard2Accent.BackColor = Color.FromArgb(6, 95, 70);
        pnlCard2Accent.Location = new Point(0, 0);
        pnlCard2Accent.Margin = new Padding(3, 4, 3, 4);
        pnlCard2Accent.Name = "pnlCard2Accent";
        pnlCard2Accent.Size = new Size(3, 104);
        pnlCard2Accent.TabIndex = 0;
        // 
        // pnlCard1
        // 
        pnlCard1.BackColor = Color.White;
        pnlCard1.BorderStyle = BorderStyle.FixedSingle;
        pnlCard1.Controls.Add(lblFleetDelta);
        pnlCard1.Controls.Add(lblFleet);
        pnlCard1.Controls.Add(lblFleetTitle);
        pnlCard1.Controls.Add(pnlCard1Accent);
        pnlCard1.Location = new Point(16, 13);
        pnlCard1.Margin = new Padding(3, 4, 3, 4);
        pnlCard1.Name = "pnlCard1";
        pnlCard1.Size = new Size(177, 103);
        pnlCard1.TabIndex = 0;
        // 
        // lblFleetDelta
        // 
        lblFleetDelta.AutoSize = true;
        lblFleetDelta.Font = new Font("Segoe UI", 8F);
        lblFleetDelta.ForeColor = Color.FromArgb(107, 114, 128);
        lblFleetDelta.Location = new Point(14, 75);
        lblFleetDelta.Name = "lblFleetDelta";
        lblFleetDelta.Size = new Size(17, 19);
        lblFleetDelta.TabIndex = 3;
        lblFleetDelta.Text = "0";
        // 
        // lblFleet
        // 
        lblFleet.AutoSize = true;
        lblFleet.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblFleet.ForeColor = Color.FromArgb(30, 27, 75);
        lblFleet.Location = new Point(14, 35);
        lblFleet.Name = "lblFleet";
        lblFleet.Size = new Size(40, 46);
        lblFleet.TabIndex = 2;
        lblFleet.Text = "0";
        // 
        // lblFleetTitle
        // 
        lblFleetTitle.AutoSize = true;
        lblFleetTitle.Font = new Font("Segoe UI", 7F);
        lblFleetTitle.ForeColor = Color.FromArgb(156, 163, 175);
        lblFleetTitle.Location = new Point(14, 11);
        lblFleetTitle.Name = "lblFleetTitle";
        lblFleetTitle.Size = new Size(75, 15);
        lblFleetTitle.TabIndex = 1;
        lblFleetTitle.Text = "TOTAL FLEET";
        // 
        // pnlCard1Accent
        // 
        pnlCard1Accent.BackColor = Color.FromArgb(216, 90, 48);
        pnlCard1Accent.Location = new Point(0, 0);
        pnlCard1Accent.Margin = new Padding(3, 4, 3, 4);
        pnlCard1Accent.Name = "pnlCard1Accent";
        pnlCard1Accent.Size = new Size(3, 104);
        pnlCard1Accent.TabIndex = 0;
        // 
        // pnlMain
        // 
        pnlMain.BackColor = Color.FromArgb(248, 247, 255);
        pnlMain.Controls.Add(pnlRight);
        pnlMain.Controls.Add(pnlLeft);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(0, 213);
        pnlMain.Margin = new Padding(3, 4, 3, 4);
        pnlMain.Name = "pnlMain";
        pnlMain.Padding = new Padding(16, 0, 16, 19);
        pnlMain.Size = new Size(1103, 694);
        pnlMain.TabIndex = 2;
        // 
        // pnlRight
        // 
        pnlRight.Controls.Add(pnlTopVehicles);
        pnlRight.Controls.Add(pnlFleetStatus);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(576, 0);
        pnlRight.Margin = new Padding(3, 4, 3, 4);
        pnlRight.Name = "pnlRight";
        pnlRight.Size = new Size(511, 675);
        pnlRight.TabIndex = 1;
        // 
        // pnlTopVehicles
        // 
        pnlTopVehicles.Controls.Add(pnlBars);
        pnlTopVehicles.Controls.Add(lblTopVehiclesTitle);
        pnlTopVehicles.Dock = DockStyle.Fill;
        pnlTopVehicles.Location = new Point(0, 213);
        pnlTopVehicles.Margin = new Padding(3, 4, 3, 4);
        pnlTopVehicles.Name = "pnlTopVehicles";
        pnlTopVehicles.Size = new Size(511, 462);
        pnlTopVehicles.TabIndex = 1;
        // 
        // pnlBars
        // 
        pnlBars.AutoScroll = true;
        pnlBars.Dock = DockStyle.Fill;
        pnlBars.Location = new Point(0, 37);
        pnlBars.Margin = new Padding(3, 4, 3, 4);
        pnlBars.Name = "pnlBars";
        pnlBars.Size = new Size(511, 425);
        pnlBars.TabIndex = 1;
        // 
        // lblTopVehiclesTitle
        // 
        lblTopVehiclesTitle.Dock = DockStyle.Top;
        lblTopVehiclesTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTopVehiclesTitle.ForeColor = Color.FromArgb(30, 27, 75);
        lblTopVehiclesTitle.Location = new Point(0, 0);
        lblTopVehiclesTitle.Name = "lblTopVehiclesTitle";
        lblTopVehiclesTitle.Size = new Size(511, 37);
        lblTopVehiclesTitle.TabIndex = 0;
        lblTopVehiclesTitle.Text = "Top Vehicles";
        // 
        // pnlFleetStatus
        // 
        pnlFleetStatus.Controls.Add(dgvFleetStatus);
        pnlFleetStatus.Controls.Add(lblFleetStatusTitle);
        pnlFleetStatus.Dock = DockStyle.Top;
        pnlFleetStatus.Location = new Point(0, 0);
        pnlFleetStatus.Margin = new Padding(3, 4, 3, 4);
        pnlFleetStatus.Name = "pnlFleetStatus";
        pnlFleetStatus.Padding = new Padding(0, 0, 0, 13);
        pnlFleetStatus.Size = new Size(511, 213);
        pnlFleetStatus.TabIndex = 0;
        // 
        // dgvFleetStatus
        // 
        dgvFleetStatus.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvFleetStatus.Dock = DockStyle.Fill;
        dgvFleetStatus.Location = new Point(0, 37);
        dgvFleetStatus.Margin = new Padding(3, 4, 3, 4);
        dgvFleetStatus.Name = "dgvFleetStatus";
        dgvFleetStatus.RowHeadersWidth = 51;
        dgvFleetStatus.Size = new Size(511, 163);
        dgvFleetStatus.TabIndex = 1;
        // 
        // lblFleetStatusTitle
        // 
        lblFleetStatusTitle.Dock = DockStyle.Top;
        lblFleetStatusTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblFleetStatusTitle.ForeColor = Color.FromArgb(30, 27, 75);
        lblFleetStatusTitle.Location = new Point(0, 0);
        lblFleetStatusTitle.Name = "lblFleetStatusTitle";
        lblFleetStatusTitle.Size = new Size(511, 37);
        lblFleetStatusTitle.TabIndex = 0;
        lblFleetStatusTitle.Text = "Fleet Status";
        // 
        // pnlLeft
        // 
        pnlLeft.Controls.Add(dgvRecent);
        pnlLeft.Controls.Add(lblRecentTitle);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Location = new Point(16, 0);
        pnlLeft.Margin = new Padding(3, 4, 3, 4);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(0, 0, 9, 0);
        pnlLeft.Size = new Size(560, 675);
        pnlLeft.TabIndex = 0;
        // 
        // dgvRecent
        // 
        dgvRecent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvRecent.Dock = DockStyle.Fill;
        dgvRecent.Location = new Point(0, 37);
        dgvRecent.Margin = new Padding(3, 4, 3, 4);
        dgvRecent.Name = "dgvRecent";
        dgvRecent.RowHeadersWidth = 51;
        dgvRecent.Size = new Size(551, 638);
        dgvRecent.TabIndex = 1;
        // 
        // lblRecentTitle
        // 
        lblRecentTitle.Dock = DockStyle.Top;
        lblRecentTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRecentTitle.ForeColor = Color.FromArgb(30, 27, 75);
        lblRecentTitle.Location = new Point(0, 0);
        lblRecentTitle.Name = "lblRecentTitle";
        lblRecentTitle.Size = new Size(551, 37);
        lblRecentTitle.TabIndex = 0;
        lblRecentTitle.Text = "Recent Rentals";
        // 
        // DashboardControl
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 247, 255);
        Controls.Add(pnlMain);
        Controls.Add(pnlKPI);
        Controls.Add(pnlTopBar);
        Margin = new Padding(3, 4, 3, 4);
        Name = "DashboardControl";
        Size = new Size(1103, 907);
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        pnlKPI.ResumeLayout(false);
        pnlCard4.ResumeLayout(false);
        pnlCard4.PerformLayout();
        pnlCard3.ResumeLayout(false);
        pnlCard3.PerformLayout();
        pnlCard2.ResumeLayout(false);
        pnlCard2.PerformLayout();
        pnlCard1.ResumeLayout(false);
        pnlCard1.PerformLayout();
        pnlMain.ResumeLayout(false);
        pnlRight.ResumeLayout(false);
        pnlTopVehicles.ResumeLayout(false);
        pnlFleetStatus.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvFleetStatus).EndInit();
        pnlLeft.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
        ResumeLayout(false);
    }
}
