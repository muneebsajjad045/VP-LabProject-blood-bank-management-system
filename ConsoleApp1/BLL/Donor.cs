using System;

namespace BloodBankManagementSystem.BLL
{
    /// <summary>
    /// Donor Entity representing registered blood donors.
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
    }
}

