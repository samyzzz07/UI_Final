using System;
using System.Windows.Forms;
using CarRental.DB;

namespace CarRental;

public partial class SuppliersControl : UserControl
{
    private SuppliersDB db = new SuppliersDB();

    public SuppliersControl()
    {
        InitializeComponent();
        Load += SuppliersControl_Load;
    }

    private void SuppliersControl_Load(object sender, EventArgs e)
    {
        LoadSuppliers();
    }

    private void LoadSuppliers()
    {
        dgvSuppliers.DataSource = db.GetAllSuppliers();
        ApplyGridConfiguration();
        EnsureActionColumns();
    }

    private void ApplyGridConfiguration()
    {
        if (dgvSuppliers.Columns.Count == 0)
        {
            return;
        }

        SetHeaderIfExists("SupplierID", "ID");
        SetHeaderIfExists("SupplierName", "Name");
        SetHeaderIfExists("VehicleInStock", "In Stock");
        SetHeaderIfExists("VehiclesSupplied", "Supplied");
    }

    private void EnsureActionColumns()
    {
        if (dgvSuppliers.Columns["colEdit"] == null)
        {
            dgvSuppliers.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colEdit",
                HeaderText = string.Empty,
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                Width = 70
            });
        }

        if (dgvSuppliers.Columns["colDelete"] == null)
        {
            dgvSuppliers.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colDelete",
                HeaderText = string.Empty,
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 70
            });
        }
    }

    private void SetHeaderIfExists(string columnName, string headerText)
    {
        if (dgvSuppliers.Columns.Contains(columnName))
        {
            dgvSuppliers.Columns[columnName].HeaderText = headerText;
        }
    }

    private void btnAddSupplier_Click(object sender, EventArgs e)
    {
        using var form = new SupplierEditForm(0);
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadSuppliers();
        }
    }

    private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
        {
            return;
        }

        var columnName = dgvSuppliers.Columns[e.ColumnIndex].Name;
        var supplierIdValue = dgvSuppliers.Rows[e.RowIndex].Cells["SupplierID"].Value;
        if (supplierIdValue == null || !int.TryParse(supplierIdValue.ToString(), out var supplierID))
        {
            return;
        }

        if (columnName == "colEdit")
        {
            using var form = new SupplierEditForm(supplierID);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadSuppliers();
            }
        }
        else if (columnName == "colDelete")
        {
            var result = MessageBox.Show(
                "Delete this supplier?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.DeleteSupplier(supplierID);
                LoadSuppliers();
            }
        }
    }
}
