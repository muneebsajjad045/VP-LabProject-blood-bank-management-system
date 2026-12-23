namespace BloodBank.Web.BLL;

/// <summary>
/// User entity representing system administrators and staff members.
/// </summary>
public class User
{
    public const string AdminRole = "Admin";
    public const string StaffRole = "Staff";
    public static readonly string[] Roles = [StaffRole, AdminRole];

    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Contact { get; set; }
    public string? Address { get; set; }
    public string UserType { get; set; } = StaffRole;
    public DateTime AddedDate { get; set; } = DateTime.Now;

    public bool IsAdmin => UserType.Equals(AdminRole, StringComparison.OrdinalIgnoreCase);
}
