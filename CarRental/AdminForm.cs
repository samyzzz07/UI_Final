using System;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace CarRental;

public partial class AdminForm : Form
{
    private readonly DashboardControl _dashboardControl;
    private readonly FleetControl _fleetControl;
    private readonly CustomersControl _customersControl;
    private readonly RentalControl _rentalControl;
    private readonly ReturnsControl _returnsControl;
    private readonly SuppliersControl _suppliersControl;
    private readonly ReportsControl _reportsControl;

    public AdminForm()
    {
        InitializeComponent();
        LogoutButtonHelper.AddLogoutButton(this);

        _dashboardControl = new DashboardControl();
        _fleetControl = new FleetControl();
        _customersControl = new CustomersControl();
        _rentalControl = new RentalControl();
        _returnsControl = new ReturnsControl();
        _suppliersControl = new SuppliersControl();
        _reportsControl = new ReportsControl();
    }

    private void AdminForm_Load(object sender, EventArgs e)
    {
        ShowPanel(_dashboardControl, btnDashboard);
    }

    private void ShowPanel(UserControl panel, Button activeBtn)
    {
        pnlContent.Controls.Clear();
        panel.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(panel);

        foreach (Control control in pnlSidebar.Controls)
        {
            if (control is Button btn)
            {
                btn.BackColor = AppTheme.Sidebar;
                btn.ForeColor = AppTheme.SidebarText;

                if (btn is IconButton iconBtn)
                {
                    iconBtn.IconColor = AppTheme.SidebarText;
                }
            }
        }

        activeBtn.BackColor = AppTheme.SidebarActiveBg;
        activeBtn.ForeColor = AppTheme.SidebarActive;

        if (activeBtn is IconButton activeIcon)
        {
            activeIcon.IconColor = AppTheme.SidebarActive;
        }

        if (panel is DashboardControl dashboard)
        {
            dashboard.LoadDashboard();
        }
    }

    private void btnDashboard_Click(object sender, EventArgs e) => ShowPanel(_dashboardControl, btnDashboard);
    private void btnFleet_Click(object sender, EventArgs e) => ShowPanel(_fleetControl, btnFleet);
    private void btnCustomers_Click(object sender, EventArgs e) => ShowPanel(_customersControl, btnCustomers);
    private void btnRentals_Click(object sender, EventArgs e) => ShowPanel(_rentalControl, btnRentals);
    private void btnReturns_Click(object sender, EventArgs e) => ShowPanel(_returnsControl, btnReturns);
    private void btnSuppliers_Click(object sender, EventArgs e) => ShowPanel(_suppliersControl, btnSuppliers);
    private void btnReports_Click(object sender, EventArgs e) => ShowPanel(_reportsControl, btnReports);
}
