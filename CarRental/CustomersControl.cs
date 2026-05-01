using System;
using System.Windows.Forms;
using CarRental.DB;

namespace CarRental;

public partial class CustomersControl : UserControl
{
    private CustomersDB db = new CustomersDB();

    public CustomersControl()
    {
        InitializeComponent();
        Load += CustomersControl_Load;
    }

    private void CustomersControl_Load(object sender, EventArgs e)
    {
        LoadCustomers();
    }

    private void LoadCustomers()
    {
        dgvCustomers.DataSource = db.GetAllCustomers();
        ApplyGridConfiguration();
        EnsureActionColumns();
    }

    private void ApplyGridConfiguration()
    {
        if (dgvCustomers.Columns.Count == 0)
        {
            return;
        }

        SetHeaderIfExists("SSN", "SSN");
        SetHeaderIfExists("CName", "Name");
        SetHeaderIfExists("Email", "Email");
        SetHeaderIfExists("PhoneNumber", "Phone");
        SetHeaderIfExists("City", "City");

        SetVisibleIfExists("Birthdate", false);
        SetVisibleIfExists("DriversLicenseNumber", false);
        SetVisibleIfExists("HouseNumber", false);
        SetVisibleIfExists("Street", false);
        SetVisibleIfExists("District", false);
    }

    private void EnsureActionColumns()
    {
        if (dgvCustomers.Columns["colEdit"] == null)
        {
            dgvCustomers.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colEdit",
                HeaderText = string.Empty,
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                Width = 70
            });
        }

        if (dgvCustomers.Columns["colDelete"] == null)
        {
            dgvCustomers.Columns.Add(new DataGridViewButtonColumn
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
        if (dgvCustomers.Columns.Contains(columnName))
        {
            dgvCustomers.Columns[columnName].HeaderText = headerText;
        }
    }

    private void SetVisibleIfExists(string columnName, bool visible)
    {
        if (dgvCustomers.Columns.Contains(columnName))
        {
            dgvCustomers.Columns[columnName].Visible = visible;
        }
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        dgvCustomers.DataSource = db.SearchCustomers(txtSearch.Text);
        ApplyGridConfiguration();
        EnsureActionColumns();
    }

    private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
        {
            return;
        }

        var columnName = dgvCustomers.Columns[e.ColumnIndex].Name;
        var ssnValue = dgvCustomers.Rows[e.RowIndex].Cells["SSN"].Value;
        if (ssnValue == null || !int.TryParse(ssnValue.ToString(), out var ssn))
        {
            return;
        }

        if (columnName == "colEdit")
        {
            using var form = new CustomerEditForm(ssn);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCustomers();
            }
        }
        else if (columnName == "colDelete")
        {
            var result = MessageBox.Show(
                "Delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.DeleteCustomer(ssn);
                LoadCustomers();
            }
        }
    }

    private void btnAddCustomer_Click(object sender, EventArgs e)
    {
        using var form = new CustomerEditForm(0);
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadCustomers();
        }
    }
}
