namespace BloodBankManagementSystem.BLL
{
    /// <summary>
    /// Session tracker for the currently authenticated user in the desktop application.
    /// </summary>
    public static class Session
    {
        public static User? CurrentUser { get; private set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin => CurrentUser?.UserType?.Equals("Admin", System.StringComparison.OrdinalIgnoreCase) == true;

        public static void Login(User user)
        {
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}

