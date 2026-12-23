namespace BloodBank.Web.BLL;

public static class BloodGroups
{
    public static readonly string[] All = ["O+", "O-", "A+", "A-", "B+", "B-", "AB+", "AB-"];

    public static readonly string[] Genders = ["Male", "Female", "Other"];

    /// <summary>Minimum gap between whole-blood donations (8 weeks).</summary>
    public const int DonationIntervalDays = 56;
}
