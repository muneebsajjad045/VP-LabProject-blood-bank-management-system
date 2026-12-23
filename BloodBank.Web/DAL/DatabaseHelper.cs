using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace BloodBank.Web.DAL;

/// <summary>
/// Centralized database access helper for Microsoft SQL Server.
/// Provides parameterized async querying, password hashing and automatic database initialization.
/// </summary>
public sealed class DatabaseHelper
{
    private const string DefaultConnectionString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BloodBankDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";

    private readonly ILogger<DatabaseHelper> _logger;

    public DatabaseHelper(IConfiguration configuration, ILogger<DatabaseHelper> logger)
    {
        _logger = logger;
        var configured = configuration.GetConnectionString("BloodBankDB");
        ConnectionString = string.IsNullOrWhiteSpace(configured) ? DefaultConnectionString : configured;
    }

    public string ConnectionString { get; }

    public SqlConnection GetConnection() => new(ConnectionString);

    public static SqlParameter Param(string name, object? value) => new(name, value ?? DBNull.Value);

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            await using var conn = GetConnection();
            await conn.OpenAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Database connection test failed");
            return false;
        }
    }

    /// <summary>Executes a SELECT query and maps every row with <paramref name="map"/>.</summary>
    public async Task<List<T>> QueryAsync<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
    {
        await using var conn = GetConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(parameters);
        await conn.OpenAsync();

        var results = new List<T>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(map(reader));
        }
        return results;
    }

    /// <summary>Executes an INSERT, UPDATE or DELETE and returns the affected row count.</summary>
    public async Task<int> ExecuteNonQueryAsync(string sql, params SqlParameter[] parameters)
    {
        await using var conn = GetConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(parameters);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>Executes a query that returns a single value.</summary>
    public async Task<object?> ExecuteScalarAsync(string sql, params SqlParameter[] parameters)
    {
        await using var conn = GetConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(parameters);
        await conn.OpenAsync();
        return await cmd.ExecuteScalarAsync();
    }

    public static string? GetNullableString(SqlDataReader r, string column)
    {
        var value = r[column];
        return value is DBNull ? null : (string)value;
    }

    /// <summary>SHA-256 hash (lowercase hex) for password storage.</summary>
    public static string HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password)) return string.Empty;
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
    }

    /// <summary>
    /// Verifies a password against the stored value. Supports SHA-256 hashes and,
    /// for the seed accounts, plain-text passwords.
    /// </summary>
    public static bool VerifyPassword(string inputPassword, string storedPassword)
    {
        if (string.IsNullOrEmpty(inputPassword) || string.IsNullOrEmpty(storedPassword))
            return false;

        if (string.Equals(inputPassword, storedPassword, StringComparison.Ordinal))
            return true;

        return string.Equals(HashPassword(inputPassword), storedPassword, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Self-healing initialization: creates the database and the required tables (with seed data) if missing.
    /// </summary>
    public async Task EnsureDatabaseCreatedAsync()
    {
        try
        {
            var builder = new SqlConnectionStringBuilder(ConnectionString);
            string databaseName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            await using (var master = new SqlConnection(builder.ConnectionString))
            {
                await master.OpenAsync();
                await using var cmd = new SqlCommand(
                    "IF DB_ID(@name) IS NULL BEGIN DECLARE @sql NVARCHAR(400) = N'CREATE DATABASE ' + QUOTENAME(@name); EXEC(@sql); END",
                    master);
                cmd.Parameters.AddWithValue("@name", databaseName);
                await cmd.ExecuteNonQueryAsync();
            }

            await ExecuteNonQueryAsync(CreateUsersTableSql);
            await ExecuteNonQueryAsync(CreateDonorsTableSql);
        }
        catch (Exception ex)
        {
            // The app still starts; the login page reports a friendly database error.
            _logger.LogError(ex, "Could not create or verify the BloodBankDB database");
        }
    }

    private const string CreateUsersTableSql = """
        IF OBJECT_ID('dbo.tbl_users', 'U') IS NULL
        BEGIN
            CREATE TABLE dbo.tbl_users (
                user_id     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                full_name   NVARCHAR(100)     NOT NULL,
                username    NVARCHAR(50)      NOT NULL UNIQUE,
                email       NVARCHAR(100)     NOT NULL,
                password    NVARCHAR(255)     NOT NULL,
                contact     NVARCHAR(30)      NULL,
                address     NVARCHAR(255)     NULL,
                user_type   NVARCHAR(20)      NOT NULL DEFAULT 'Staff',
                added_date  DATETIME          NOT NULL DEFAULT GETDATE()
            );

            INSERT INTO dbo.tbl_users (full_name, username, email, password, contact, address, user_type)
            VALUES
            (N'Muneeb Sajjad (Admin)', N'admin', N'muneeb@bloodbank.org', N'admin123', N'0300-1234567', N'Air University, Islamabad', N'Admin'),
            (N'Ahmed Zia Khan (Staff)', N'staff', N'ahmed@bloodbank.org', N'staff123', N'0312-9876543', N'Air University, Islamabad', N'Staff'),
            (N'Dr. Sarah Malik', N'dr.sarah', N'sarah.malik@hospital.org', N'sarah123', N'0333-5551212', N'Sector F-8, Islamabad', N'Staff');
        END;
        """;

    private const string CreateDonorsTableSql = """
        IF OBJECT_ID('dbo.tbl_donors', 'U') IS NULL
        BEGIN
            CREATE TABLE dbo.tbl_donors (
                donor_id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                first_name         NVARCHAR(50)      NOT NULL,
                last_name          NVARCHAR(50)      NOT NULL,
                email              NVARCHAR(100)     NULL,
                contact            NVARCHAR(30)      NOT NULL,
                gender             NVARCHAR(15)      NOT NULL,
                address            NVARCHAR(255)     NULL,
                blood_group        NVARCHAR(10)      NOT NULL,
                age                INT               NULL,
                last_donation_date DATE              NULL,
                added_date         DATETIME          NOT NULL DEFAULT GETDATE(),
                added_by           INT               NULL,
                CONSTRAINT FK_tbl_donors_tbl_users FOREIGN KEY (added_by) REFERENCES dbo.tbl_users(user_id) ON DELETE SET NULL
            );

            CREATE NONCLUSTERED INDEX IX_tbl_donors_blood_group ON dbo.tbl_donors(blood_group);

            INSERT INTO dbo.tbl_donors (first_name, last_name, email, contact, gender, address, blood_group, age, last_donation_date, added_by)
            VALUES
            (N'Hamza', N'Ali', N'hamza.ali@email.com', N'0301-4455667', N'Male', N'G-9/1, Islamabad', N'O+', 24, '2026-08-15', 1),
            (N'Fatima', N'Zahra', N'fatima.z@email.com', N'0321-1122334', N'Female', N'F-10/2, Islamabad', N'A+', 22, '2026-09-01', 1),
            (N'Usman', N'Tariq', N'usman.t@email.com', N'0345-9988776', N'Male', N'Rawalpindi Saddar', N'B+', 28, '2026-07-20', 2),
            (N'Ayesha', N'Rehman', N'ayesha.r@email.com', N'0313-7766554', N'Female', N'Bahria Town, Rawalpindi', N'AB+', 26, '2026-06-10', 1),
            (N'Bilal', N'Hussain', N'bilal.h@email.com', N'0300-3344556', N'Male', N'I-8/3, Islamabad', N'O-', 31, '2026-05-18', 2),
            (N'Zainab', N'Bibi', N'zainab.b@email.com', N'0334-2233445', N'Female', N'Chaklala Scheme 3', N'A-', 25, '2026-10-02', 1),
            (N'Kashif', N'Mehmood', N'kashif.m@email.com', N'0302-6677889', N'Male', N'PWD Islamabad', N'B-', 34, '2026-09-12', 2),
            (N'Maryam', N'Nawaz', N'maryam.n@email.com', N'0315-8899001', N'Female', N'DHA Phase 2, Islamabad', N'AB-', 23, '2026-08-25', 1),
            (N'Omer', N'Farooq', N'omer.f@email.com', N'0323-4433221', N'Male', N'G-11/4, Islamabad', N'O+', 29, '2026-04-14', 2),
            (N'Hina', N'Altaf', N'hina.a@email.com', N'0346-5544332', N'Female', N'Soan Gardens, Islamabad', N'A+', 27, '2026-03-30', 1);
        END;
        """;
}
