using BloodBank.Web.BLL;
using BloodBank.Web.DAL;

namespace BloodBank.Web;

/// <summary>
/// Command-line self check: <c>dotnet run -- --smoke-test</c>
/// </summary>
public static class SmokeTests
{
    public static async Task RunAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<DatabaseHelper>();
        var users = services.GetRequiredService<UserDAL>();
        var donors = services.GetRequiredService<DonorDAL>();
        int failures = 0;

        Console.WriteLine("=================================================================");
        Console.WriteLine("  Blood Bank Management System (Blazor) - Automated Verification");
        Console.WriteLine("=================================================================\n");

        Console.Write("[TEST 1] Database connection... ");
        if (!await db.TestConnectionAsync())
        {
            Console.WriteLine("FAILED (check the connection string in appsettings.json)");
            return;
        }
        Console.WriteLine("PASSED");

        Console.Write("[TEST 2] Authentication (admin / admin123)... ");
        var admin = await users.AuthenticateAsync("admin", "admin123");
        Report(admin is { IsAdmin: true }, $"signed in as {admin?.FullName}");

        Console.Write("[TEST 3] Wrong password is rejected... ");
        Report(await users.AuthenticateAsync("admin", "wrong-password") is null, "rejected");

        Console.Write("[TEST 4] User list... ");
        var allUsers = await users.GetAllAsync();
        Report(allUsers.Count >= 2, $"{allUsers.Count} users");

        Console.Write("[TEST 5] Donors and blood group breakdown... ");
        var allDonors = await donors.GetAllAsync();
        var counts = await donors.GetCountsByBloodGroupAsync();
        Report(allDonors.Count == await donors.GetTotalDonorsCountAsync(), $"{allDonors.Count} donors");
        foreach (var (group, count) in counts)
        {
            Console.WriteLine($"           - {group,-4}: {count}");
        }

        Console.Write("[TEST 6] User CRUD (insert -> authenticate -> update -> delete)... ");
        string name = $"test_{Guid.NewGuid():N}"[..13];
        var temp = new User { FullName = "Temporary Test User", Username = name, Email = $"{name}@example.com", Password = "Password@123" };
        bool ok = await users.InsertAsync(temp);
        var created = ok ? await users.AuthenticateAsync(name, "Password@123") : null;
        if (created is not null)
        {
            created.FullName = "Renamed Test User";
            ok = await users.UpdateAsync(created, updatePassword: false)
                 && await users.AuthenticateAsync(name, "Password@123") is not null
                 && await users.DeleteAsync(created.UserId);
        }
        Report(ok && created is not null, "insert, hashed login, update and delete verified");

        Console.WriteLine(failures == 0 ? "\nAll verification tests passed." : $"\n{failures} test(s) failed.");

        void Report(bool passed, string detail)
        {
            if (!passed) failures++;
            Console.WriteLine(passed ? $"PASSED ({detail})" : "FAILED");
        }
    }
}
