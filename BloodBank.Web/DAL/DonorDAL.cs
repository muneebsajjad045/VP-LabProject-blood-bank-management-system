using BloodBank.Web.BLL;
using Microsoft.Data.SqlClient;
using static BloodBank.Web.DAL.DatabaseHelper;

namespace BloodBank.Web.DAL;

/// <summary>
/// Data access layer for donor management and blood group statistics.
/// </summary>
public sealed class DonorDAL(DatabaseHelper db)
{
    private const string SelectSql = """
        SELECT d.donor_id, d.first_name, d.last_name, d.email, d.contact, d.gender, d.address,
               d.blood_group, d.age, d.last_donation_date, d.added_date, d.added_by,
               u.full_name AS added_by_name
        FROM dbo.tbl_donors d
        LEFT JOIN dbo.tbl_users u ON d.added_by = u.user_id
        """;

    public Task<List<Donor>> GetAllAsync() =>
        db.QueryAsync(SelectSql + " ORDER BY d.donor_id DESC", Map);

    public async Task<bool> InsertAsync(Donor donor)
    {
        const string sql = """
            INSERT INTO dbo.tbl_donors
                (first_name, last_name, email, contact, gender, address, blood_group, age, last_donation_date, added_date, added_by)
            VALUES
                (@firstName, @lastName, @email, @contact, @gender, @address, @bloodGroup, @age, @lastDonationDate, GETDATE(), @addedBy)
            """;

        var rows = await db.ExecuteNonQueryAsync(sql, [.. CommonParameters(donor), Param("@addedBy", donor.AddedBy)]);
        return rows > 0;
    }

    public async Task<bool> UpdateAsync(Donor donor)
    {
        const string sql = """
            UPDATE dbo.tbl_donors
            SET first_name = @firstName, last_name = @lastName, email = @email, contact = @contact,
                gender = @gender, address = @address, blood_group = @bloodGroup, age = @age,
                last_donation_date = @lastDonationDate
            WHERE donor_id = @donorId
            """;

        var rows = await db.ExecuteNonQueryAsync(sql, [.. CommonParameters(donor), Param("@donorId", donor.DonorId)]);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int donorId)
    {
        var rows = await db.ExecuteNonQueryAsync("DELETE FROM dbo.tbl_donors WHERE donor_id = @donorId", Param("@donorId", donorId));
        return rows > 0;
    }

    public async Task<int> GetTotalDonorsCountAsync() =>
        Convert.ToInt32(await db.ExecuteScalarAsync("SELECT COUNT(*) FROM dbo.tbl_donors"));

    public async Task<Dictionary<string, int>> GetCountsByBloodGroupAsync()
    {
        var counts = BloodGroups.All.ToDictionary(g => g, _ => 0, StringComparer.OrdinalIgnoreCase);
        var rows = await db.QueryAsync(
            "SELECT blood_group, COUNT(*) AS cnt FROM dbo.tbl_donors GROUP BY blood_group",
            r => (Group: r.GetString(0), Count: r.GetInt32(1)));

        foreach (var (group, count) in rows)
        {
            counts[group] = count;
        }
        return counts;
    }

    private static SqlParameter[] CommonParameters(Donor donor) =>
    [
        Param("@firstName", donor.FirstName.Trim()),
        Param("@lastName", donor.LastName.Trim()),
        Param("@email", donor.Email?.Trim()),
        Param("@contact", donor.Contact.Trim()),
        Param("@gender", donor.Gender),
        Param("@address", donor.Address),
        Param("@bloodGroup", donor.BloodGroup),
        Param("@age", donor.Age),
        Param("@lastDonationDate", donor.LastDonationDate)
    ];

    private static Donor Map(SqlDataReader r) => new()
    {
        DonorId = (int)r["donor_id"],
        FirstName = (string)r["first_name"],
        LastName = (string)r["last_name"],
        Email = GetNullableString(r, "email"),
        Contact = (string)r["contact"],
        Gender = (string)r["gender"],
        Address = GetNullableString(r, "address"),
        BloodGroup = (string)r["blood_group"],
        Age = r["age"] is DBNull ? null : (int)r["age"],
        LastDonationDate = r["last_donation_date"] is DBNull ? null : (DateTime)r["last_donation_date"],
        AddedDate = (DateTime)r["added_date"],
        AddedBy = r["added_by"] is DBNull ? null : (int)r["added_by"],
        AddedByName = GetNullableString(r, "added_by_name")
    };
}
