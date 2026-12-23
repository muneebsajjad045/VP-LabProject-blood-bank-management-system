using System;

namespace BloodBankManagementSystem.BLL
{
    /// <summary>
    /// User Entity representing system administrators and staff members.
    /// </summary>
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Contact { get; set; }
        public string? Address { get; set; }
        public string UserType { get; set; } = "Staff"; // "Admin" or "Staff"
        public DateTime AddedDate { get; set; } = DateTime.Now;
    }
}

