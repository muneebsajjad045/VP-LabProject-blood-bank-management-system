using System.ComponentModel.DataAnnotations;

namespace BloodBank.Web.BLL;

/// <summary>
/// Form model for registering or editing a donor, with validation rules.
/// </summary>
public class DonorInput : IValidatableObject
{
    private string? _email;
    private string? _address;

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, ErrorMessage = "First name can be at most 50 characters.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, ErrorMessage = "Last name can be at most 50 characters.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a blood group.")]
    public string? BloodGroup { get; set; }

    [Required(ErrorMessage = "Choose a gender.")]
    public string? Gender { get; set; }

    [Required(ErrorMessage = "Age is required.")]
    [Range(18, 65, ErrorMessage = "Donors must be between 18 and 65 years old.")]
    public int? Age { get; set; }

    [Required(ErrorMessage = "Contact number is required.")]
    [RegularExpression(@"^[0-9+\-\s()]{7,30}$", ErrorMessage = "Enter a valid phone number, e.g. 0300-1234567.")]
    public string Contact { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    public string? Email
    {
        get => _email;
        set => _email = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public DateTime? LastDonationDate { get; set; }

    [StringLength(255, ErrorMessage = "Address can be at most 255 characters.")]
    public string? Address
    {
        get => _address;
        set => _address = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (LastDonationDate?.Date > DateTime.Today)
        {
            yield return new ValidationResult("The last donation date can't be in the future.", [nameof(LastDonationDate)]);
        }
    }

    public static DonorInput From(Donor d) => new()
    {
        FirstName = d.FirstName,
        LastName = d.LastName,
        BloodGroup = d.BloodGroup,
        Gender = d.Gender,
        Age = d.Age,
        Contact = d.Contact,
        Email = d.Email,
        LastDonationDate = d.LastDonationDate,
        Address = d.Address
    };

    public Donor ToDonor(int donorId = 0) => new()
    {
        DonorId = donorId,
        FirstName = FirstName.Trim(),
        LastName = LastName.Trim(),
        BloodGroup = BloodGroup!,
        Gender = Gender!,
        Age = Age,
        Contact = Contact.Trim(),
        Email = Email,
        LastDonationDate = LastDonationDate?.Date,
        Address = Address
    };
}
