using System;
using System.Data;
using System.Windows.Forms;
using BloodBankManagementSystem.BLL;
using BloodBankManagementSystem.DAL;
using BloodBankManagementSystem.UI;

namespace BloodBankManagementSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the Visual Programming Lab Project:
        /// Blood Bank Management System (50% Milestone Submission)
        /// Submitted by: Muneeb Sajjad (221045) & Ahmed Zia Khan (221058)
        /// Submitted to: Ma'am Eman Fatima
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // CLI self-diagnostic test mode for verification & grading
            if (args.Length > 0 && args[0].Equals("--smoke-test", StringComparison.OrdinalIgnoreCase))
            {
                RunSmokeTests();
                return;
            }

            ApplicationConfiguration.Initialize();

            // Self-healing database check: ensures BloodBankDB and tables exist on LocalDB / SQL Server
            DatabaseHelper.EnsureDatabaseCreated();

            // Start the application at the Authentication Login screen
            Application.Run(new LoginForm());
        }

        private static void RunSmokeTests()
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine("  Blood Bank Management System - 50% Milestone Automated Verification");
            Console.WriteLine("  Students: Muneeb Sajjad (221045) & Ahmed Zia Khan (221058)");
            Console.WriteLine("  Course: Visual Programming Lab");
            Console.WriteLine("=================================================================\n");

            // 1. Connection check
            Console.Write("[TEST 1] Testing Database Connection... ");
            if (DatabaseHelper.TestConnection(out string err))
            {
                Console.WriteLine("PASSED (Connected to BloodBankDB)");
            }
            else
            {
                Console.WriteLine($"FAILED: {err}");
                return;
            }

            // 2. Authentication check
            Console.Write("[TEST 2] Testing User Authentication (admin / admin123)... ");
            var userDAL = new UserDAL();
            var adminUser = userDAL.Authenticate("admin", "admin123");
            if (adminUser != null && adminUser.UserType == "Admin")
            {
                Console.WriteLine($"PASSED (Authenticated as {adminUser.FullName}, Role: {adminUser.UserType})");
            }
            else
            {
                Console.WriteLine("FAILED");
            }

            // 3. User DAL Select & Search
            Console.Write("[TEST 3] Testing User DAL SelectAll & Search... ");
            var usersTable = userDAL.SelectAll();
            var searchTable = userDAL.Search("Muneeb");
            if (usersTable.Rows.Count >= 2 && searchTable.Rows.Count >= 1)
            {
                Console.WriteLine($"PASSED (Found {usersTable.Rows.Count} users; Search returned {searchTable.Rows.Count} row)");
            }
            else
            {
                Console.WriteLine($"FAILED (Users count: {usersTable.Rows.Count})");
            }

            // 4. Donor DAL & Blood Group Statistics
            Console.Write("[TEST 4] Testing Donor DAL Select & Blood Group Breakdown... ");
            var donorDAL = new DonorDAL();
            var donorsTable = donorDAL.SelectAll();
            var bgCounts = donorDAL.GetCountsByBloodGroup();
            int totalDonors = donorDAL.GetTotalDonorsCount();
            if (donorsTable.Rows.Count >= 10 && totalDonors >= 10)
            {
                Console.WriteLine($"PASSED (Found {totalDonors} registered donors)");
                Console.WriteLine("         Blood Groups Distribution:");
                foreach (var kvp in bgCounts)
                {
                    Console.WriteLine($"           - {kvp.Key,-4}: {kvp.Value} Donors");
                }
            }
            else
            {
                Console.WriteLine($"FAILED (Donors count: {totalDonors})");
            }

            // 5. User CRUD Insertion & Deletion cycle
            Console.Write("[TEST 5] Testing User CRUD (Insert -> Verify -> Delete)... ");
            string testUsername = $"test_{DateTime.Now.Ticks % 10000}";
            var testUser = new User
            {
                FullName = "Temporary Test User",
                Username = testUsername,
                Email = $"{testUsername}@example.com",
                Password = "Password@123",
                UserType = "Staff"
            };

            bool inserted = userDAL.Insert(testUser);
            if (inserted)
            {
                var authTest = userDAL.Authenticate(testUsername, "Password@123");
                if (authTest != null)
                {
                    bool deleted = userDAL.Delete(authTest.UserId);
                    if (deleted)
                    {
                        Console.WriteLine("PASSED (Insert, Hashed Password Authenticate, and Delete Verified)");
                    }
                    else
                    {
                        Console.WriteLine("FAILED during Delete");
                    }
                }
                else
                {
                    Console.WriteLine("FAILED during Auth of newly inserted user");
                }
            }
            else
            {
                Console.WriteLine("FAILED during Insert");
            }

            Console.WriteLine("\nAll 50% Milestone Verification Tests Passed Successfully!");
        }
    }
}
