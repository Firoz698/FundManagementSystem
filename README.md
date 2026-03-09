# 💰 Fund Management System
**ASP.NET Core MVC 8 · Entity Framework Core · SQL Server · Bootstrap 5**

A complete community fund management system to track member contributions, donations, and financial balance.

---

## 🚀 Quick Start

### Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 / VS Code / Rider

### Setup Steps

**1. Clone / extract the project**
```bash
cd FundManagementSystem
```

**2. Update connection string** in `appsettings.json`:
```json
"DefaultConnection": "Server=.;Database=FundManagementDB;Trusted_Connection=True;TrustServerCertificate=True"
```
*(Change `Server=.` to your SQL Server instance name if needed)*

**3. Restore NuGet packages**
```bash
dotnet restore
```

**4. Run EF Core Migrations**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```
> This creates the database with seed data (3 sample members, 5 fund entries, 3 donations)

**5. Run the application**
```bash
dotnet run
```
Open: `https://localhost:5001` or `http://localhost:5000`

---

## 📁 Project Structure

```
FundManagementSystem/
├── Controllers/
│   ├── HomeController.cs          # Dashboard
│   ├── UsersController.cs         # Member CRUD
│   ├── FundsController.cs         # Fund CRUD
│   ├── DonationsController.cs     # Donation CRUD
│   └── ReportsController.cs       # Reports + Excel export
│
├── Models/
│   ├── User.cs                    # Member entity
│   ├── Fund.cs                    # Fund contribution entity
│   └── Donation.cs               # Donation/expense entity
│
├── ViewModels/
│   ├── DashboardViewModel.cs      # Dashboard data
│   ├── UserViewModel.cs           # User form (with file upload)
│   ├── FundViewModel.cs           # Fund form (with file upload)
│   └── DonationViewModel.cs       # Donation form (with file upload)
│
├── Services/
│   ├── IUserService.cs / UserService.cs
│   ├── IFundService.cs / FundService.cs
│   └── IDonationService.cs / DonationService.cs
│
├── Data/
│   └── AppDbContext.cs            # EF Core DbContext + Seed data
│
├── Helpers/
│   └── ImageHelper.cs             # Image upload, validation, deletion
│
├── Views/
│   ├── Home/Index.cshtml          # Dashboard with charts
│   ├── Users/                     # Index, Create, Edit, Details
│   ├── Funds/                     # Index, Create, Edit
│   ├── Donations/                 # Index, Create, Edit
│   ├── Reports/                   # Fund, Donation, UserFund, Monthly
│   └── Shared/_Layout.cshtml      # Main admin layout
│
└── wwwroot/
    └── uploads/
        ├── users/                 # Member profile images
        ├── funds/                 # Fund receipt images
        └── donations/            # Donation images
```

---

## 🗄️ Database Schema

```sql
-- Users (Members)
Users (Id, Name, Phone, Address, ProfileImage, JoinDate)

-- Funds (Contributions)
Funds (Id, UserId FK→Users, Amount, PaymentImage, PaymentNote, Date)

-- Donations (Expenses)
Donations (Id, Title, Description, Amount, Image, Date)
```

---

## ✨ Features

| Feature | Details |
|---|---|
| **Dashboard** | Stats cards, Chart.js bar chart, doughnut chart, recent activity |
| **Members** | CRUD, profile images, paginated list, search, fund history |
| **Fund Collection** | CRUD, receipt images, filter by member/date range, pagination |
| **Donations** | CRUD, supporting images, date filtering |
| **Fund Report** | Table + totals + Excel export |
| **Donation Report** | Table + totals + Excel export |
| **Member Report** | Per-member fund history with stats |
| **Monthly Report** | Full-year monthly breakdown with bar chart |
| **Image Upload** | Unique filenames, 5MB limit, type validation |
| **Image Preview** | Live preview before upload |
| **Pagination** | X.PagedList for all list views |
| **Validation** | Model validation + anti-forgery tokens |
| **Excel Export** | ClosedXML with styled headers and totals |

---

## 📦 NuGet Packages

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0" />
<PackageReference Include="ClosedXML" Version="0.102.2" />
<PackageReference Include="iTextSharp.LGPLv2.Core" Version="3.4.18" />
<PackageReference Include="X.PagedList.Mvc.Core" Version="9.1.3" />
```

---

## 🔧 EF Core Migration Commands

```bash
# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migration / create database
dotnet ef database update

# Remove last migration (if needed)
dotnet ef migrations remove

# Drop and recreate (reset)
dotnet ef database drop
dotnet ef database update
```

---

## 🎨 UI Preview

- **Sidebar**: Dark green (`#0f2d1f`) admin sidebar with section groupings
- **Cards**: Gradient stat cards (green/blue/red/gold)
- **Font**: Plus Jakarta Sans (Google Fonts)
- **Theme**: Professional green-tinted finance theme
- **Charts**: Chart.js bar chart (monthly) + doughnut (balance summary)
- **Responsive**: Bootstrap 5 mobile-friendly

---

## 📝 Notes

- Images are stored in `wwwroot/uploads/{users|funds|donations}/`
- File size limit: **5MB per image**
- Allowed image types: `.jpg`, `.jpeg`, `.png`, `.gif`, `.webp`
- Seed data is applied automatically on first migration
- Currency display uses **৳ (BDT - Bangladeshi Taka)** — change as needed
