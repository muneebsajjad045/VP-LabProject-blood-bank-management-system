using System;
using System.Configuration;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace BloodBankManagementSystem.DAL
{
    /// <summary>
    /// Centralized Database Access Helper for Microsoft SQL Server.
    /// Provides parameterized querying, automatic LocalDB initialization, and connection management.
    /// </summary>
    public static class DatabaseHelper
    {
        private static string _connectionString = string.Empty;

        static DatabaseHelper()
        {
            try
            {
                var connSetting = ConfigurationManager.ConnectionStrings["BloodBankDBConn"];
                if (connSetting != null && !string.IsNullOrWhiteSpace(connSetting.ConnectionString))
                {
                    _connectionString = connSetting.ConnectionString;
                }
                else
                {
                    _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BloodBankDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";
                }
            }
            catch
            {
                _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BloodBankDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";
            }
        }

        public static string ConnectionString
        {
            get => _connectionString;
            set => _connectionString = value;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Executes a SELECT query with parameters and returns a DataTable.
        /// </summary>
        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            var dt = new DataTable();
            using var conn = GetConnection();
            using var cmd = new SqlCommand(query, conn);
            
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        /// <summary>
        /// Executes an INSERT, UPDATE, or DELETE query with parameters and returns affected row count.
        /// </summary>
        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(query, conn);
            
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Executes a query that returns a single scalar value.
        /// </summary>
        public static object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(query, conn);

            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            conn.Open();
            return cmd.ExecuteScalar();
        }

        /// <summary>
        /// Generates a standard SHA-256 hash for secure password storage.
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            var sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }

        /// <summary>
        /// Verifies a user password against the stored password (supports both SHA-256 and plain text for backward compatibility).
        /// </summary>
        public static bool VerifyPassword(string inputPassword, string storedPassword)
        {
            if (string.IsNullOrEmpty(inputPassword) || string.IsNullOrEmpty(storedPassword))
                return false;

            // Direct match (for initial seed accounts or plain passwords)
            if (string.Equals(inputPassword, storedPassword, StringComparison.Ordinal))
                return true;

            // SHA-256 match
            string hashedInput = HashPassword(inputPassword);
            return string.Equals(hashedInput, storedPassword, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Self-healing initialization: Ensures the database and required tables exist.
        /// If not, it connects to master and executes table creation scripts.
        /// </summary>
        public static void EnsureDatabaseCreated()
        {
            try
            {
                if (TestConnection(out _))
                {
                    return; // Already exists and is reachable
                }

                // Connect to master on localdb to create BloodBankDB
                string masterConnStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";
                using (var masterConn = new SqlConnection(masterConnStr))
                {
                    masterConn.Open();
                    using var checkCmd = new SqlCommand("IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'BloodBankDB') CREATE DATABASE BloodBankDB;", masterConn);
                    checkCmd.ExecuteNonQuery();
                }

                // Now connect to BloodBankDB and create tables
                using (var dbConn = GetConnection())
                {
                    dbConn.Open();

                    string createUsersTable = @"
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
                            (N'Ahmed Zia Khan (Staff)', N'staff', N'ahmed@bloodbank.org', N'staff123', N'0312-9876543', N'Air University, Islamabad', N'Staff');
                        END;";

                    string createDonorsTable = @"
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
                                added_by           INT               NULL
                            );

                            INSERT INTO dbo.tbl_donors (first_name, last_name, email, contact, gender, address, blood_group, age, last_donation_date, added_by)
                            VALUES
                            (N'Hamza', N'Ali', N'hamza.ali@email.com', N'0301-4455667', N'Male', N'G-9/1, Islamabad', N'O+', 24, '2026-08-15', 1),
                            (N'Fatima', N'Zahra', N'fatima.z@email.com', N'0321-1122334', N'Female', N'F-10/2, Islamabad', N'A+', 22, '2026-09-01', 1),
                            (N'Usman', N'Tariq', N'usman.t@email.com', N'0345-9988776', N'Male', N'Rawalpindi Saddar', N'B+', 28, '2026-07-20', 2),
                            (N'Ayesha', N'Rehman', N'ayesha.r@email.com', N'0313-7766554', N'Female', N'Bahria Town, Rawalpindi', N'AB+', 26, '2026-06-10', 1);
                        END;";

                    using var cmd1 = new SqlCommand(createUsersTable, dbConn);
                    cmd1.ExecuteNonQuery();

                    using var cmd2 = new SqlCommand(createDonorsTable, dbConn);
                    cmd2.ExecuteNonQuery();
                }
            }
            catch
            {
                // Suppress exception during auto-detection so user gets specific error message when attempting DB operations
            }
        }
    }
}

