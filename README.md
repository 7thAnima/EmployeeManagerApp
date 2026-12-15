# EmployeeManagerApp — COMP 019 Activity 6

ASP.NET Core MVC (.NET 8), EF Core 8 and SQL Server LocalDB. This project includes manually authored equivalents of the five scaffolded views and CRUD controller. It is a local classroom demonstration, not an authenticated production application. Use fictional records only.

## Run in Visual Studio 2022 (Windows)
1. Install the ASP.NET and web development workload, .NET 8 SDK, SQL Server Express LocalDB and SSMS as needed.
2. Open `EmployeeManagerApp.csproj` in Visual Studio. Restore NuGet packages; EF Core references use 8.0.* to restore the latest matching 8.0 patch. The database connection is configured in `appsettings.json`.
3. In Tools > NuGet Package Manager > Package Manager Console, select EmployeeManagerApp as default project and run `Add-Migration InitialCreate`, then `Update-Database`. No migration is pre-generated, so these commands are part of the lab.
4. Press F5. Open `/Employees` on the HTTPS address shown by Visual Studio. If prompted, trust the local ASP.NET development certificate.
5. Add fictional employee records, test Details, Edit and Delete. Keep at least two records for database verification (create a third disposable record for Delete).
6. Open SSMS and connect to `(localdb)\MSSQLLocalDB` using Windows Authentication. Expand Databases > EmployeeManagerDB > Tables. Right-click dbo.Employees > Select Top 1000 Rows. Capture your real browser and SSMS results side by side.
7. Use Git > Create Git Repository in Visual Studio to publish the source to a public GitHub repository as required. Do not publish real employee data, secrets or database files. Submit the repository URL and your own screenshot.

## Validation
Full Name and Department are required; Salary must be between 1 and 1,000,000. POST requests use anti-forgery validation. The application uses SQL Server, not an in-memory substitute.

## Note
The source was prepared for the lab, but has not been compiled or run against SQL Server in the authoring environment. Run the steps above locally before submission.
