# AddressBook - ASP.NET Core 8 MVC (Skeleton)

This is a starter **Address Book** application built with **ASP.NET Core 8 (MVC)** and **Entity Framework Core (SQL Server)**.
It is configured to use **SQL Server Express** by default.

## What's included
- Minimal, working MVC skeleton (Controllers, Models, Views)
- EF Core `AppDbContext`
- `appsettings.json` with connection string for `.\SQLEXPRESS`
- Basic CRUD pages: Index, Create, Edit, Details, Delete
- README with step-by-step and "video-style" tutorial

---

## Prerequisites
1. Install **.NET 8 SDK** (https://dotnet.microsoft.com)
2. Install **SQL Server Express** and **SQL Server Management Studio (SSMS)** (optional but recommended)
3. (Optional) Visual Studio 2022/2023 or VS Code with C# extension

---

## How to run (quick)
1. Open a terminal in the project folder (where AddressBook.Core.csproj is located).
2. Restore packages:
   ```
   dotnet restore
   ```
3. Create EF migration (you need Microsoft.EntityFrameworkCore.Tools):
   ```
   dotnet tool install --global dotnet-ef --version 8.0.0
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   If migrations fail, ensure your connection string points to a running SQL Express instance.
4. Run the app:
   ```
   dotnet run
   ```
5. Open `https://localhost:5001` (or the URL printed by the CLI). Default route shows Contacts list.

---

## Connection string
By default the project uses:
`Server=.\SQLEXPRESS;Database=AddressBookDB;Trusted_Connection=True;TrustServerCertificate=True;`

If SQL Express is not on your machine, you can:
- Install SQL Server Express
- Or change to LocalDB for local development:
  `Server=(localdb)\MSSQLLocalDB;Database=AddressBookDB;Trusted_Connection=True;`

---

## ER Diagram (simple)
See `erd.svg` for a minimal entity relationship diagram (Contact table).

---

## Video-style tutorial (text steps)
1. **Open Visual Studio or VS Code**  
   - If Visual Studio: File → Open → Folder → select this project folder.  
   - If VS Code: `code .` then install C# extension.

2. **Restore packages** (`dotnet restore`)  
3. **Install dotnet-ef tool** (if not installed): `dotnet tool install --global dotnet-ef --version 8.0.0`  
4. **Run migrations**: `dotnet ef migrations add InitialCreate` then `dotnet ef database update`  
5. **Inspect DB**: Open SSMS → connect to `.\SQLEXPRESS` → verify `AddressBookDB` and `Contacts` table.  
6. **Run app**: `dotnet run` → open browser.  
7. **Add contacts**: Use Create page.  
8. **Search**: Use search box on Index.  
9. **Extend**: Add user auth (Identity), import/export CSV, API endpoints.

---

## Next steps I can help with:
- Add Identity for login & roles.
- Seed sample data.
- Dockerfile and docker-compose for SQL.
- Mobile API endpoints for Android/iOS apps.
- Full scaffolding with Visual Studio scaffolder.

If you want, I can now:
- Generate a full ZIP you can download (included here)
- Add Identity & Role-based templates
- Create a step-by-step with screenshots

