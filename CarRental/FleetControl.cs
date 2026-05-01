using System;
using System.Data;
using System.Windows.Forms;
using CarRental.DB;

namespace CarRental;

public partial class FleetControl : UserControl
{
    private CarsDB db = new CarsDB();

    public FleetControl()
    {
        InitializeComponent();
        Load += FleetControl_Load;
    }

    private void FleetControl_Load(object sender, EventArgs e)
    {
        if (cmbStatus.Items.Count > 0)
        {
            cmbStatus.SelectedIndex = 0;
        }

        if (cmbType.Items.Count > 0)
        {
            cmbType.SelectedIndex = 0;
        }

        LoadCars();
    }

    private void LoadCars()
    {
        dgvCars.DataSource = db.GetAllVehicles();
        ApplyGridConfiguration();
        EnsureActionColumns();
    }

    private void ApplyGridConfiguration()
    {
        if (dgvCars.Columns.Count == 0)
        {
            return;
        }

        SetHeaderIfExists("VehicleID", "ID");
        SetHeaderIfExists("VStatus", "Status");
        SetHeaderIfExists("VType", "Type");
        SetHeaderIfExists("Family", "Model");
        SetHeaderIfExists("BrandName", "Brand");
        SetHeaderIfExists("VYear", "Year");
        SetHeaderIfExists("LicensePlate", "Plate");
        SetHeaderIfExists("DailyRate", "Rate/day");
        SetHeaderIfExists("Mileage", "Mileage");

        SetVisibleIfExists("Colour", false);
        SetVisibleIfExists("OriginCountry", false);
    }

    private void EnsureActionColumns()
    {
        if (dgvCars.Columns["colEdit"] == null)
        {
            var editColumn = new DataGridViewButtonColumn
            {
                Name = "colEdit",
                HeaderText = string.Empty,
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                Width = 70
            };
            dgvCars.Columns.Add(editColumn);
        }

        if (dgvCars.Columns["colDelete"] == null)
        {
            var deleteColumn = new DataGridViewButtonColumn
            {
                Name = "colDelete",
                HeaderText = string.Empty,
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 70
            };
            dgvCars.Columns.Add(deleteColumn);
        }
    }

    private void SetHeaderIfExists(string columnName, string headerText)
    {
        if (dgvCars.Columns.Contains(columnName))
        {
            dgvCars.Columns[columnName].HeaderText = headerText;
        }
    }

    private void SetVisibleIfExists(string columnName, bool visible)
    {
        if (dgvCars.Columns.Contains(columnName))
        {
            dgvCars.Columns[columnName].Visible = visible;
        }
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        var statusText = cmbStatus.SelectedItem?.ToString() ?? "All";
        var statusFilter = string.Equals(statusText, "All Status", StringComparison.OrdinalIgnoreCase)
            ? "All"
            : statusText;

        dgvCars.DataSource = db.SearchVehicles(txtSearch.Text, statusFilter);
        ApplyGridConfiguration();
        EnsureActionColumns();
    }

    private void dgvCars_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
        {
            return;
        }

        var columnName = dgvCars.Columns[e.ColumnIndex].Name;
        var vehicleIdValue = dgvCars.Rows[e.RowIndex].Cells["VehicleID"].Value;
        if (vehicleIdValue == null || !int.TryParse(vehicleIdValue.ToString(), out var vehicleId))
        {
            return;
        }

        if (columnName == "colEdit")
        {
            using var form = new VehicleEditForm(vehicleId);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCars();
            }
        }
        else if (columnName == "colDelete")
        {
            var result = MessageBox.Show(
                "Delete this vehicle?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.DeleteVehicle(vehicleId);
                LoadCars();
            }
        }
    }

    private void btnAddVehicle_Click(object sender, EventArgs e)
    {
        using var form = new VehicleEditForm(0);
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadCars();
        }
    }
}
