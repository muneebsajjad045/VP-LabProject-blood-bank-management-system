namespace BloodBank.Web.BLL;

/// <summary>
/// Donor entity representing a registered blood donor.
/// </summary>
public class Donor
{
    public int DonorId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? Email { get; set; }
    public string Contact { get; set; } = string.Empty;
    public string Gender { get; set; } = "Male";
    public string? Address { get; set; }
    public string BloodGroup { get; set; } = "O+";
    public int? Age { get; set; }
    public DateTime? LastDonationDate { get; set; }
    public DateTime AddedDate { get; set; } = DateTime.Now;
    public int? AddedBy { get; set; }
    public string? AddedByName { get; set; }

    /// <summary>Days left until the donor can give whole blood again (0 when eligible now).</summary>
    public int DaysUntilEligible => LastDonationDate is { } last
        ? Math.Max(0, BloodGroups.DonationIntervalDays - (DateTime.Today - last.Date).Days)
        : 0;

    public bool IsEligible => DaysUntilEligible == 0;
}
