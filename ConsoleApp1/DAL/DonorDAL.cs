using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using BloodBankManagementSystem.BLL;

namespace BloodBankManagementSystem.DAL
{
    /// <summary>
    /// Data Access Layer for Donor Management & Blood Inventory Tracking.
    /// </summary>
    public class DonorDAL
    {
        public DataTable SelectAll()
        {
            string query = @"
                SELECT 
                    d.donor_id AS [Donor ID],
                    d.first_name + ' ' + d.last_name AS [Donor Name],
                    d.blood_group AS [Blood Group],
                    d.gender AS [Gender],
                    d.age AS [Age],
                    d.contact AS [Contact],
                    d.email AS [Email],
                    d.address AS [Address],
                    d.last_donation_date AS [Last Donated],
                    d.added_date AS [Added Date],
                    u.full_name AS [Added By]
                FROM dbo.tbl_donors d
                LEFT JOIN dbo.tbl_users u ON d.added_by = u.user_id
                ORDER BY d.donor_id DESC";

            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable Search(string keyword)
        {
            string query = @"
                SELECT 
                    d.donor_id AS [Donor ID],
                    d.first_name + ' ' + d.last_name AS [Donor Name],
                    d.blood_group AS [Blood Group],
                    d.gender AS [Gender],
                    d.age AS [Age],
                    d.contact AS [Contact],
                    d.email AS [Email],
                    d.address AS [Address],
                    d.last_donation_date AS [Last Donated],
                    d.added_date AS [Added Date],
                    u.full_name AS [Added By]
                FROM dbo.tbl_donors d
                LEFT JOIN dbo.tbl_users u ON d.added_by = u.user_id
                WHERE d.first_name LIKE @keyword 
                   OR d.last_name LIKE @keyword 
                   OR (d.first_name + ' ' + d.last_name) LIKE @keyword
                   OR d.blood_group LIKE @keyword 
                   OR d.contact LIKE @keyword 
                   OR d.email LIKE @keyword 
                   OR d.address LIKE @keyword
                ORDER BY d.donor_id DESC";

            var parameters = new[]
            {
                new SqlParameter("@keyword", $"%{keyword}%")
            };

            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public bool Insert(Donor donor)
        {
            string query = @"
                INSERT INTO dbo.tbl_donors 
                (first_name, last_name, email, contact, gender, address, blood_group, age, last_donation_date, added_date, added_by)
                VALUES 
                (@firstName, @lastName, @email, @contact, @gender, @address, @bloodGroup, @age, @lastDonationDate, GETDATE(), @addedBy)";

            var parameters = new[]
            {
                new SqlParameter("@firstName", donor.FirstName.Trim()),
                new SqlParameter("@lastName", donor.LastName.Trim()),
                new SqlParameter("@email", (object?)donor.Email?.Trim() ?? DBNull.Value),
                new SqlParameter("@contact", donor.Contact.Trim()),
                new SqlParameter("@gender", donor.Gender),
                new SqlParameter("@address", (object?)donor.Address ?? DBNull.Value),
                new SqlParameter("@bloodGroup", donor.BloodGroup),
                new SqlParameter("@age", (object?)donor.Age ?? DBNull.Value),
                new SqlParameter("@lastDonationDate", (object?)donor.LastDonationDate ?? DBNull.Value),
                new SqlParameter("@addedBy", (object?)donor.AddedBy ?? DBNull.Value)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        public bool Update(Donor donor)
        {
            string query = @"
                UPDATE dbo.tbl_donors
                SET first_name = @firstName,
                    last_name = @lastName,
                    email = @email,
                    contact = @contact,
                    gender = @gender,
                    address = @address,
                    blood_group = @bloodGroup,
                    age = @age,
                    last_donation_date = @lastDonationDate
                WHERE donor_id = @donorId";

            var parameters = new[]
            {
                new SqlParameter("@firstName", donor.FirstName.Trim()),
                new SqlParameter("@lastName", donor.LastName.Trim()),
                new SqlParameter("@email", (object?)donor.Email?.Trim() ?? DBNull.Value),
                new SqlParameter("@contact", donor.Contact.Trim()),
                new SqlParameter("@gender", donor.Gender),
                new SqlParameter("@address", (object?)donor.Address ?? DBNull.Value),
                new SqlParameter("@bloodGroup", donor.BloodGroup),
                new SqlParameter("@age", (object?)donor.Age ?? DBNull.Value),
                new SqlParameter("@lastDonationDate", (object?)donor.LastDonationDate ?? DBNull.Value),
                new SqlParameter("@donorId", donor.DonorId)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        public bool Delete(int donorId)
        {
            string query = "DELETE FROM dbo.tbl_donors WHERE donor_id = @donorId";
            var parameters = new[]
            {
                new SqlParameter("@donorId", donorId)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        public int GetTotalDonorsCount()
        {
            string query = "SELECT COUNT(*) FROM dbo.tbl_donors";
            object? result = DatabaseHelper.ExecuteScalar(query);
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public Dictionary<string, int> GetCountsByBloodGroup()
        {
            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "O+", 0 }, { "O-", 0 },
                { "A+", 0 }, { "A-", 0 },
                { "B+", 0 }, { "B-", 0 },
                { "AB+", 0 }, { "AB-", 0 }
            };

            string query = "SELECT blood_group, COUNT(*) AS [count] FROM dbo.tbl_donors GROUP BY blood_group";
            var dt = DatabaseHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                string bg = row["blood_group"]?.ToString() ?? string.Empty;
                int count = Convert.ToInt32(row["count"]);
                if (dict.ContainsKey(bg))
                {
                    dict[bg] = count;
                }
                else
                {
                    dict[bg] = count;
                }
            }

            return dict;
        }
    }
}

