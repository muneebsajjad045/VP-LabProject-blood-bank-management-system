using BloodBank.Web.BLL;
using Microsoft.Data.SqlClient;
using static BloodBank.Web.DAL.DatabaseHelper;

namespace BloodBank.Web.DAL;

/// <summary>
/// Data access layer for system users (authentication and CRUD).
/// </summary>
public sealed class UserDAL(DatabaseHelper db)
{
    private const string SelectSql = """
        SELECT user_id, full_name, username, email, password, contact, address, user_type, added_date
        FROM dbo.tbl_users
        """;

    public Task<List<User>> GetAllAsync() =>
        db.QueryAsync(SelectSql + " ORDER BY user_id DESC", r => Map(r, includePassword: false));

    public async Task<User?> AuthenticateAsync(string usernameOrEmail, string password)
    {
        var matches = await db.QueryAsync(
            SelectSql + " WHERE username = @login OR email = @login",
            r => Map(r, includePassword: true),
            Param("@login", usernameOrEmail.Trim()));

        var user = matches.FirstOrDefault(u => VerifyPassword(password, u.Password));
        if (user is not null)
        {
            user.Password = string.Empty; // never keep the hash around
        }
        return user;
    }

    public async Task<bool> InsertAsync(User user)
    {
        const string sql = """
            INSERT INTO dbo.tbl_users (full_name, username, email, password, contact, address, user_type, added_date)
            VALUES (@fullName, @username, @email, @password, @contact, @address, @userType, GETDATE())
            """;

        var rows = await db.ExecuteNonQueryAsync(sql,
            [.. CommonParameters(user), Param("@password", HashPassword(user.Password))]);
        return rows > 0;
    }

    /// <summary>Updates a user. The password is only changed when <paramref name="updatePassword"/> is true.</summary>
    public async Task<bool> UpdateAsync(User user, bool updatePassword)
    {
        bool changePassword = updatePassword && !string.IsNullOrWhiteSpace(user.Password);
        string sql = $"""
            UPDATE dbo.tbl_users
            SET full_name = @fullName, username = @username, email = @email,
                contact = @contact, address = @address, user_type = @userType
                {(changePassword ? ", password = @password" : "")}
            WHERE user_id = @userId
            """;

        List<SqlParameter> parameters = [.. CommonParameters(user), Param("@userId", user.UserId)];
        if (changePassword)
        {
            parameters.Add(Param("@password", HashPassword(user.Password)));
        }

        var rows = await db.ExecuteNonQueryAsync(sql, [.. parameters]);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int userId)
    {
        var rows = await db.ExecuteNonQueryAsync("DELETE FROM dbo.tbl_users WHERE user_id = @userId", Param("@userId", userId));
        return rows > 0;
    }

    public async Task<bool> UsernameExistsAsync(string username, int excludeUserId = 0) =>
        Convert.ToInt32(await db.ExecuteScalarAsync(
            "SELECT COUNT(*) FROM dbo.tbl_users WHERE username = @username AND user_id <> @excludeUserId",
            Param("@username", username.Trim()), Param("@excludeUserId", excludeUserId))) > 0;

    public async Task<bool> EmailExistsAsync(string email, int excludeUserId = 0) =>
        Convert.ToInt32(await db.ExecuteScalarAsync(
            "SELECT COUNT(*) FROM dbo.tbl_users WHERE email = @email AND user_id <> @excludeUserId",
            Param("@email", email.Trim()), Param("@excludeUserId", excludeUserId))) > 0;

    public async Task<int> GetTotalUsersCountAsync() =>
        Convert.ToInt32(await db.ExecuteScalarAsync("SELECT COUNT(*) FROM dbo.tbl_users"));

    private static SqlParameter[] CommonParameters(User user) =>
    [
        Param("@fullName", user.FullName.Trim()),
        Param("@username", user.Username.Trim()),
        Param("@email", user.Email.Trim()),
        Param("@contact", user.Contact),
        Param("@address", user.Address),
        Param("@userType", user.UserType)
    ];

    private static User Map(SqlDataReader r, bool includePassword) => new()
    {
        UserId = (int)r["user_id"],
        FullName = (string)r["full_name"],
        Username = (string)r["username"],
        Email = (string)r["email"],
        Password = includePassword ? (string)r["password"] : string.Empty,
        Contact = GetNullableString(r, "contact"),
        Address = GetNullableString(r, "address"),
        UserType = (string)r["user_type"],
        AddedDate = (DateTime)r["added_date"]
    };
}
