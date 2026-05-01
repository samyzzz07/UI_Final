using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CarRental.DB;

public class RentalsDB
{
    public DataTable GetAvailableVehicles()
    {
        try
        {
            using var conn = new SqlConnection(DBHelper.ConnStr);
            using var cmd = new SqlCommand("SELECT * FROM dbo.GetAvailableCars()", conn);
            using var adapter = new SqlDataAdapter(cmd);
            var table = new DataTable();

            conn.Open();
            adapter.Fill(table);
            return table;
        }
        catch
        {
            throw;
        }
    }

    public DataTable GetCustomerBySSN(int ssn)
    {
        try
        {
            using var conn = new SqlConnection(DBHelper.ConnStr);
            using var cmd = new SqlCommand("GetCustomerBySSN", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@SSN", SqlDbType.Int).Value = ssn;
            using var adapter = new SqlDataAdapter(cmd);
            var table = new DataTable();

            conn.Open();
            adapter.Fill(table);
            return table;
        }
        catch
        {
            throw;
        }
    }

    public int CalculateRentalCost(int vehicleID, string startDate, string endDate)
    {
        try
        {
            using var conn = new SqlConnection(DBHelper.ConnStr);
            using var cmd = new SqlCommand("SELECT dbo.CalculateRentalCost(@VehicleID, @StartDate, @EndDate)", conn);
            cmd.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleID;
            cmd.Parameters.Add("@StartDate", SqlDbType.VarChar).Value = startDate;
            cmd.Parameters.Add("@EndDate", SqlDbType.VarChar).Value = endDate;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result == DBNull.Value || result == null ? 0 : Convert.ToInt32(result);
        }
        catch
        {
            throw;
        }
    }

    public void CreateRental(int rentalID, int ssn, int vehicleID, int paymentID, string startDate, string endDate, int amount)
    {
        using var conn = new SqlConnection(DBHelper.ConnStr);
        conn.Open();

        using var transaction = conn.BeginTransaction();

        try
        {
            using var paymentCmd = new SqlCommand(@"
                INSERT INTO Payment (PaymentID, Amount)
                VALUES (@PaymentID, @Amount);
            ", conn, transaction);
            paymentCmd.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;
            paymentCmd.Parameters.Add("@Amount", SqlDbType.Int).Value = amount;

            paymentCmd.ExecuteNonQuery();

            using var rentalCmd = new SqlCommand(@"
                INSERT INTO Rental (RentalID, SSN, VehicleID, PaymentID, StartDate, EndDate)
                VALUES (@RentalID, @SSN, @VehicleID, @PaymentID, @StartDate, @EndDate);
            ", conn, transaction);
            rentalCmd.Parameters.Add("@RentalID", SqlDbType.Int).Value = rentalID;
            rentalCmd.Parameters.Add("@SSN", SqlDbType.Int).Value = ssn;
            rentalCmd.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleID;
            rentalCmd.Parameters.Add("@PaymentID", SqlDbType.Int).Value = paymentID;
            rentalCmd.Parameters.Add("@StartDate", SqlDbType.VarChar).Value = startDate;
            rentalCmd.Parameters.Add("@EndDate", SqlDbType.VarChar).Value = endDate;

            rentalCmd.ExecuteNonQuery();

            transaction.Commit();
        }
        catch
        {
            try
            {
                transaction.Rollback();
            }
            catch
            {
                // Ignore rollback failures and rethrow the original exception.
            }

            throw;
        }
    }
}
