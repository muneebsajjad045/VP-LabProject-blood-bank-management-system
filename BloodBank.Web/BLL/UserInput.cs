using System.ComponentModel.DataAnnotations;

namespace BloodBank.Web.BLL;

/// <summary>
/// Form model for creating or editing a system user, with validation rules.
/// </summary>
public class UserInput : IValidatableObject
{
    private string? _password;
    private string? _contact;
    private string? _address;

    /// <summary>True when creating a new user (password becomes required).</summary>
    public bool IsNew { get; set; } = true;

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, ErrorMessage = "Full name can be at most 100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be 3–50 characters.")]
    [RegularExpression(@"^[A-Za-z0-9._\-]+$", ErrorMessage = "Use letters, numbers, dots, dashes or underscores only.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    public string? Password
    {
        get => _password;
        set => _password = string.IsNullOrEmpty(value) ? null : value;
    }

    [StringLength(30)]
    public string? Contact
    {
        get => _contact;
        set => _contact = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    [StringLength(255)]
    public string? Address
    {
        get => _address;
        set => _address = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    [Required]
    public string UserType { get; set; } = User.StaffRole;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsNew && Password is null)
        {
            yield return new ValidationResult("A password is required for new users.", [nameof(Password)]);
        }
    }

    public static UserInput From(User u) => new()
    {
        IsNew = false,
        FullName = u.FullName,
        Username = u.Username,
        Email = u.Email,
        Contact = u.Contact,
        Address = u.Address,
        UserType = u.UserType
    };

    public User ToUser(int userId = 0) => new()
    {
        UserId = userId,
        FullName = FullName.Trim(),
        Username = Username.Trim(),
        Email = Email.Trim(),
        Password = Password ?? string.Empty,
        Contact = Contact,
        Address = Address,
        UserType = UserType
    };
}
