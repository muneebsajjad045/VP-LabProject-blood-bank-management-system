using BloodBank.Web;
using BloodBank.Web.Components;
using BloodBank.Web.DAL;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

// Blood Bank Management System - Blazor Web App
// Visual Programming Lab Project: Muneeb Sajjad (221045) & Ahmed Zia Khan (221058)

bool runSmokeTests = args.Contains("--smoke-test", StringComparer.OrdinalIgnoreCase);
var builder = WebApplication.CreateBuilder(args.Where(a => !a.Equals("--smoke-test", StringComparison.OrdinalIgnoreCase)).ToArray());

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "BloodBank.Auth";
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/access-denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Data access layer
builder.Services.AddSingleton<DatabaseHelper>();
builder.Services.AddSingleton<UserDAL>();
builder.Services.AddSingleton<DonorDAL>();

var app = builder.Build();

// Self-healing database check: creates BloodBankDB and its tables if they are missing.
await app.Services.GetRequiredService<DatabaseHelper>().EnsureDatabaseCreatedAsync();

if (runSmokeTests)
{
    await SmokeTests.RunAsync(app.Services);
    return;
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapPost("/account/logout", async (HttpContext context, IAntiforgery antiforgery) =>
{
    if (!await antiforgery.IsRequestValidAsync(context))
    {
        return Results.BadRequest();
    }

    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.LocalRedirect("~/login?signedOut=true");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
