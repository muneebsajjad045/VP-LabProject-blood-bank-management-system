# Blood Bank Management System

A web application for running a blood bank's donor registry: staff sign in, register and look up blood donors, see who is eligible to donate again, and administrators manage who can use the system.

The project started as a Windows Forms desktop app and has been converted to a **Blazor Web App** with a redesigned interface. Both versions are in this solution and share the same SQL Server database.

- **Course:** Visual Programming Lab, Air University, Islamabad
- **Authors:** Muneeb Sajjad (221045) & Ahmed Zia Khan (221058)
- **Supervisor:** Ma'am Eman Fatima

---

## Features

| Area | What it does |
|---|---|
| **Sign in** | Username or email plus password, cookie-based sessions, sign out, redirect back to the page you asked for. |
| **Dashboard** | Totals for donors, donors ready to donate, recent donations and system users; donor count per blood group (click a group to filter); recently registered donors. |
| **Donors** | Register, edit and delete donors. Instant search by name, phone (with or without dashes), email or address. Filter by blood group and eligibility. Paging. Eligibility badge based on the 56-day gap between whole-blood donations. |
| **Users** (admins only) | Add, edit and delete staff and admin accounts. Search and role filter. Guards against deleting yourself, deleting the last admin, or changing your own role. Usernames and emails must be unique. |
| **Validation** | Field-level messages for required fields, age 18–65, phone and email format, no future donation dates, password length. |
| **Responsive UI** | Sidebar layout that collapses into a menu on phones; dialogs, confirmations and notifications. |

---

## Technologies

| Layer | Technology |
|---|---|
| Language | C# (.NET 10) |
| Web frontend | Blazor Web App: static server rendering plus Interactive Server components (`.razor`), custom CSS (no UI framework) |
| Authentication | ASP.NET Core cookie authentication, role-based authorization (`Admin`, `Staff`), antiforgery protection |
| Data access | ADO.NET with `Microsoft.Data.SqlClient` 7.1.2, async parameterized queries |
| Database | Microsoft SQL Server / SQL Server Express / LocalDB |
| Passwords | SHA-256 hashes for accounts created in the app |
| Desktop version | Windows Forms (`net10.0-windows`) |

---

## Solution structure

```
ConsoleApp1.slnx                  Visual Studio solution (both projects)
│
├── BloodBank.Web/                Blazor web application (main project)
│   ├── Program.cs                Startup: services, authentication, logout endpoint
│   ├── SmokeTests.cs             Command-line self check (--smoke-test)
│   ├── appsettings.json          Connection string and logging
│   ├── BLL/                      Business layer: entities and form models with validation
│   │   ├── Donor.cs, User.cs, BloodGroups.cs
│   │   └── DonorInput.cs, UserInput.cs
│   ├── DAL/                      Data access layer
│   │   ├── DatabaseHelper.cs     Connections, query helpers, password hashing, auto database setup
│   │   ├── DonorDAL.cs           Donor CRUD and blood group statistics
│   │   └── UserDAL.cs            Authentication and user CRUD
│   ├── Components/
│   │   ├── App.razor, Routes.razor, _Imports.razor
│   │   ├── Layout/               MainLayout (sidebar), AuthLayout (sign-in page)
│   │   ├── Pages/                Login, Dashboard, Donors, Users, AccessDenied, NotFound, Error
│   │   └── Shared/               Icon, Modal, ConfirmDialog, Toaster, StatCard, BloodBadge
│   └── wwwroot/app.css           Stylesheet / design system
│
└── ConsoleApp1/                  Original Windows Forms desktop application
    ├── UI/                       LoginForm, MainDashboardForm, UsersForm, DonorsForm
    ├── BLL/, DAL/                Same layered design as the web app
    ├── App.config                Desktop connection string
    └── Database/
        └── BloodBankDB_Setup.sql Full database script: schema, indexes, foreign key, seed data
```

---

## Setup

### Requirements

- Windows 10/11 (required for the WinForms project; the web app also runs on Linux/macOS against a reachable SQL Server)
- [.NET 10 SDK](https://dotnet.microsoft.com/download) or newer
- SQL Server LocalDB (installed with Visual Studio's "ASP.NET and web development" or "Data storage" workload), SQL Server Express, or full SQL Server
- Visual Studio 2022 17.14+ / Visual Studio 2026 (optional; needed to open `.slnx` files)

### Run in Visual Studio

1. Clone the repository and open `ConsoleApp1.slnx`.
2. Right-click **BloodBank.Web**, choose **Set as Startup Project**.
3. Press **F5**. The browser opens at the app's sign-in page.

### Run from the command line

```powershell
git clone <repository-url>
cd <repository-folder>\BloodBank.Web
dotnet run
```

Open **http://localhost:5286** (or https://localhost:7082 with `dotnet run --launch-profile https`).

### Verify the setup

```powershell
cd BloodBank.Web
dotnet run -- --smoke-test
```

This checks the database connection, sign-in, wrong-password rejection, user and donor queries, the blood group breakdown, and a full user add/edit/delete cycle.

### Run the original desktop version

```powershell
cd ConsoleApp1
dotnet run
```

---

## Database configuration

### Automatic setup (default)

On startup the web app connects to the server in its connection string and, if needed:

1. creates the `BloodBankDB` database,
2. creates `tbl_users` and `tbl_donors` (with the foreign key and blood group index),
3. inserts the demo users and 10 demo donors.

Existing databases and data are never dropped or changed. With LocalDB installed, no manual database step is needed.

### Manual setup (optional)

To create the database yourself, or reset it to the demo data, run
[`ConsoleApp1/Database/BloodBankDB_Setup.sql`](ConsoleApp1/Database/BloodBankDB_Setup.sql) in SQL Server Management Studio, Azure Data Studio, or:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i ConsoleApp1\Database\BloodBankDB_Setup.sql
```

> ⚠️ The script **drops and recreates** both tables, deleting existing data.

### Connection string

The web app reads `ConnectionStrings:BloodBankDB` from `BloodBank.Web/appsettings.json`:

```json
"ConnectionStrings": {
  "BloodBankDB": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BloodBankDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;"
}
```

Common alternatives:

| Server | Connection string |
|---|---|
| SQL Server Express | `Data Source=.\\SQLEXPRESS;Initial Catalog=BloodBankDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;` |
| Full SQL Server (Windows login) | `Data Source=localhost;Initial Catalog=BloodBankDB;Integrated Security=True;TrustServerCertificate=True;` |
| SQL Server login | `Data Source=SERVER;Initial Catalog=BloodBankDB;User ID=USER;Password=PASSWORD;TrustServerCertificate=True;` |

Keep real passwords out of `appsettings.json`. Use user secrets or an environment variable instead:

```powershell
cd BloodBank.Web
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:BloodBankDB" "Data Source=...;Password=..."
# or
$env:ConnectionStrings__BloodBankDB = "Data Source=...;Password=..."
```

The desktop app uses the `BloodBankDBConn` entry in `ConsoleApp1/App.config`.

### Schema

**`tbl_users`**: system accounts

| Column | Type | Notes |
|---|---|---|
| `user_id` | INT IDENTITY | Primary key |
| `full_name` | NVARCHAR(100) | Required |
| `username` | NVARCHAR(50) | Required, unique |
| `email` | NVARCHAR(100) | Required (unique, enforced by the app) |
| `password` | NVARCHAR(255) | SHA-256 hash |
| `contact`, `address` | NVARCHAR | Optional |
| `user_type` | NVARCHAR(20) | `Admin` or `Staff` |
| `added_date` | DATETIME | Defaults to `GETDATE()` |

**`tbl_donors`**: registered donors

| Column | Type | Notes |
|---|---|---|
| `donor_id` | INT IDENTITY | Primary key |
| `first_name`, `last_name` | NVARCHAR(50) | Required |
| `email` | NVARCHAR(100) | Optional |
| `contact` | NVARCHAR(30) | Required |
| `gender` | NVARCHAR(15) | `Male`, `Female`, `Other` |
| `address` | NVARCHAR(255) | Optional |
| `blood_group` | NVARCHAR(10) | `O+ O- A+ A- B+ B- AB+ AB-` (indexed) |
| `age` | INT | 18–65 (enforced by the app) |
| `last_donation_date` | DATE | Optional |
| `added_date` | DATETIME | Defaults to `GETDATE()` |
| `added_by` | INT | FK → `tbl_users.user_id`, `ON DELETE SET NULL` |

---

## Demo accounts

| Username | Password | Role |
|---|---|---|
| `admin` | `admin123` | Admin (can manage users) |
| `staff` | `staff123` | Staff |
| `dr.sarah` | `sarah123` | Staff |

> **Security note:** the seed accounts are stored in plain text so the demo works out of the box, and the sign-in code accepts that for compatibility. Accounts created or given a new password in the app are stored as SHA-256 hashes. Change or delete the demo accounts before using the system with real data.
