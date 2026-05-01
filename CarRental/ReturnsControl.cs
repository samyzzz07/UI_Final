using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CarRental.DB;

namespace CarRental;

public partial class ReturnsControl : UserControl
{
    private ReturnsDB db = new ReturnsDB();

    public ReturnsControl()
    {
        InitializeComponent();
        Load += ReturnsControl_Load;
    }

    private void ReturnsControl_Load(object sender, EventArgs e)
    {
        LoadReturns();
    }

    private void LoadReturns()
    {
        dgvReturns.DataSource = db.GetPendingReturns();
        ApplyGridConfiguration();
        EnsureProcessColumn();
        ApplyDaysOverdueFormatting();
    }

    private void ApplyGridConfiguration()
    {
        if (dgvReturns.Columns.Count == 0)
        {
            return;
        }

        SetHeaderIfExists("RentalID", "Rental ID");
        SetHeaderIfExists("CustomerName", "Customer");
        SetHeaderIfExists("VehicleModel", "Vehicle");
        SetHeaderIfExists("LicensePlate", "Plate");
        SetHeaderIfExists("StartDate", "Start");
        SetHeaderIfExists("EndDate", "Due");
        SetHeaderIfExists("DaysOverdue", "Days Overdue");
    }

    private void EnsureProcessColumn()
    {
        if (dgvReturns.Columns["colProcess"] == null)
        {
            dgvReturns.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colProcess",
                HeaderText = string.Empty,
                Text = "Process",
                UseColumnTextForButtonValue = true,
                Width = 90
            });
        }
    }

    private void ApplyDaysOverdueFormatting()
    {
        if (!dgvReturns.Columns.Contains("DaysOverdue"))
        {
            return;
        }

        foreach (DataGridViewRow row in dgvReturns.Rows)
        {
            var value = row.Cells["DaysOverdue"].Value;
            if (value == null || !int.TryParse(value.ToString(), out var daysOverdue))
            {
                continue;
            }

            if (daysOverdue > 0)
            {
                row.Cells["DaysOverdue"].Style.ForeColor = AppTheme.BadgeRedText;
                row.Cells["DaysOverdue"].Style.Font = new Font(dgvReturns.Font, FontStyle.Bold);
            }
            else
            {
                row.Cells["DaysOverdue"].Style.ForeColor = AppTheme.BadgeGreenText;
                row.Cells["DaysOverdue"].Style.Font = new Font(dgvReturns.Font, FontStyle.Bold);
            }
        }
    }

    private bool TryGetCellText(DataGridViewRow row, string columnName, out string value)
    {
        value = string.Empty;

        if (!dgvReturns.Columns.Contains(columnName))
        {
            return false;
        }

        var cellValue = row.Cells[columnName].Value;
        if (cellValue == null)
        {
            return false;
        }

        value = cellValue.ToString() ?? string.Empty;
        return value.Length > 0;
    }

    private void SetHeaderIfExists(string columnName, string headerText)
    {
        if (dgvReturns.Columns.Contains(columnName))
        {
            dgvReturns.Columns[columnName].HeaderText = headerText;
        }
    }

    private void dgvReturns_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
        {
            return;
        }

        if (dgvReturns.Columns[e.ColumnIndex].Name != "colProcess")
        {
            return;
        }

        var row = dgvReturns.Rows[e.RowIndex];
        if (!TryGetInt(row, "RentalID", out var rentalID) ||
            !TryGetInt(row, "VehicleID", out var vehicleID) ||
            !TryGetInt(row, "PaymentID", out var paymentID))
        {
            MessageBox.Show(
                "Selected row is missing one or more required identifiers.",
                "Process Return",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var customerName = TryGetCellText(row, "CustomerName", out var customerText) ? customerText : string.Empty;
        var vehicleModel = TryGetCellText(row, "VehicleModel", out var vehicleText) ? vehicleText : string.Empty;

        var result = MessageBox.Show(
            $"Confirm return for {customerName} — {vehicleModel}?",
            "Confirm Return",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
        {
            return;
        }

        try
        {
            db.ConfirmReturn(rentalID, vehicleID, paymentID);
            MessageBox.Show(
                "Return processed successfully",
                "Returns",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            LoadReturns();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static bool TryGetInt(DataGridViewRow row, string columnName, out int value)
    {
        value = 0;
        if (!row.DataGridView!.Columns.Contains(columnName))
        {
            return false;
        }

        var raw = row.Cells[columnName].Value;
        return raw != null && int.TryParse(raw.ToString(), out value);
    }
}
