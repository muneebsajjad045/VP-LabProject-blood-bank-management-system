using System;
using System.Data;
using Microsoft.Data.SqlClient;
using BloodBankManagementSystem.BLL;

namespace BloodBankManagementSystem.DAL
{
    /// <summary>
    /// Data Access Layer for System User Management (Authentication & CRUD).
    /// </summary>
    public class UserDAL
    {
        public DataTable SelectAll()
        {
            string query = @"
                SELECT 
                    user_id AS [User ID],
                    full_name AS [Full Name],
                    username AS [Username],
                    email AS [Email],
                    user_type AS [User Type],
                    contact AS [Contact],
                    address AS [Address],
                    added_date AS [Registered On]
                FROM dbo.tbl_users
                ORDER BY user_id DESC";

            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable Search(string keyword)
        {
            string query = @"
                SELECT 
                    user_id AS [User ID],
                    full_name AS [Full Name],
                    username AS [Username],
                    email AS [Email],
                    user_type AS [User Type],
                    contact AS [Contact],
                    address AS [Address],
                    added_date AS [Registered On]
                FROM dbo.tbl_users
                WHERE full_name LIKE @keyword 
                   OR username LIKE @keyword 
                   OR email LIKE @keyword 
                   OR contact LIKE @keyword 
                   OR user_type LIKE @keyword
                ORDER BY user_id DESC";

            var parameters = new[]
            {
                new SqlParameter("@keyword", $"%{keyword}%")
            };

            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public User? Authenticate(string usernameOrEmail, string password)
        {
            string query = @"
                SELECT TOP 1 
                    user_id, full_name, username, email, password, contact, address, user_type, added_date
                FROM dbo.tbl_users
                WHERE username = @login OR email = @login";

            var parameters = new[]
            {
                new SqlParameter("@login", usernameOrEmail.Trim())
            };

            var dt = DatabaseHelper.ExecuteQuery(query, parameters);
            if (dt.Rows.Count == 0)
                return null;

            var row = dt.Rows[0];
            string storedPassword = row["password"]?.ToString() ?? string.Empty;

            if (DatabaseHelper.VerifyPassword(password, storedPassword))
            {
                return new User
                {
                    UserId = Convert.ToInt32(row["user_id"]),
                    FullName = row["full_name"]?.ToString() ?? string.Empty,
                    Username = row["username"]?.ToString() ?? string.Empty,
                    Email = row["email"]?.ToString() ?? string.Empty,
                    Password = storedPassword,
                    Contact = row["contact"]?.ToString(),
                    Address = row["address"]?.ToString(),
                    UserType = row["user_type"]?.ToString() ?? "Staff",
                    AddedDate = Convert.ToDateTime(row["added_date"])
                };
            }

            return null;
        }

        public bool Insert(User user)
        {
            string query = @"
                INSERT INTO dbo.tbl_users 
                (full_name, username, email, password, contact, address, user_type, added_date)
                VALUES 
                (@fullName, @username, @email, @password, @contact, @address, @userType, GETDATE())";

            // Hash the password securely as requested in the proposal
            string hashedPassword = DatabaseHelper.HashPassword(user.Password);

            var parameters = new[]
            {
                new SqlParameter("@fullName", user.FullName),
                new SqlParameter("@username", user.Username.Trim()),
                new SqlParameter("@email", user.Email.Trim()),
                new SqlParameter("@password", hashedPassword),
                new SqlParameter("@contact", (object?)user.Contact ?? DBNull.Value),
                new SqlParameter("@address", (object?)user.Address ?? DBNull.Value),
                new SqlParameter("@userType", user.UserType)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        public bool Update(User user, bool updatePassword = false)
        {
            string query;
            SqlParameter[] parameters;

            if (updatePassword && !string.IsNullOrWhiteSpace(user.Password))
            {
                query = @"
                    UPDATE dbo.tbl_users
                    SET full_name = @fullName,
                        username = @username,
                        email = @email,
                        password = @password,
                        contact = @contact,
                        address = @address,
                        user_type = @userType
                    WHERE user_id = @userId";

                parameters = new[]
                {
                    new SqlParameter("@fullName", user.FullName),
                    new SqlParameter("@username", user.Username.Trim()),
                    new SqlParameter("@email", user.Email.Trim()),
                    new SqlParameter("@password", DatabaseHelper.HashPassword(user.Password)),
                    new SqlParameter("@contact", (object?)user.Contact ?? DBNull.Value),
                    new SqlParameter("@address", (object?)user.Address ?? DBNull.Value),
                    new SqlParameter("@userType", user.UserType),
                    new SqlParameter("@userId", user.UserId)
                };
            }
            else
            {
                query = @"
                    UPDATE dbo.tbl_users
                    SET full_name = @fullName,
                        username = @username,
                        email = @email,
                        contact = @contact,
                        address = @address,
                        user_type = @userType
                    WHERE user_id = @userId";

                parameters = new[]
                {
                    new SqlParameter("@fullName", user.FullName),
                    new SqlParameter("@username", user.Username.Trim()),
                    new SqlParameter("@email", user.Email.Trim()),
                    new SqlParameter("@contact", (object?)user.Contact ?? DBNull.Value),
                    new SqlParameter("@address", (object?)user.Address ?? DBNull.Value),
                    new SqlParameter("@userType", user.UserType),
                    new SqlParameter("@userId", user.UserId)
                };
            }

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        public bool Delete(int userId)
        {
            string query = "DELETE FROM dbo.tbl_users WHERE user_id = @userId";
            var parameters = new[]
            {
                new SqlParameter("@userId", userId)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        public bool UsernameExists(string username, int excludeUserId = 0)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM dbo.tbl_users 
                WHERE username = @username AND user_id <> @excludeUserId";

            var parameters = new[]
            {
                new SqlParameter("@username", username.Trim()),
                new SqlParameter("@excludeUserId", excludeUserId)
            };

            object? result = DatabaseHelper.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }

        public bool EmailExists(string email, int excludeUserId = 0)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM dbo.tbl_users 
                WHERE email = @email AND user_id <> @excludeUserId";

            var parameters = new[]
            {
                new SqlParameter("@email", email.Trim()),
                new SqlParameter("@excludeUserId", excludeUserId)
            };

            object? result = DatabaseHelper.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }

        public int GetTotalUsersCount()
        {
            string query = "SELECT COUNT(*) FROM dbo.tbl_users";
            object? result = DatabaseHelper.ExecuteScalar(query);
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }
    }
}

