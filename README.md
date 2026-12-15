# Activity 8 | Equipment
Open EmployeeManagerApp.csproj with Visual Studio 2022, ASP.NET workload, .NET 8 and SQL Server LocalDB. Restore NuGet packages. Bootstrap 5 loads from jsDelivr.

## Database setup
This project retains 20261215132415_InitialCreate and includes a manually prepared 20261215140500_AddEquipmentTable migration. Do not generate the same migration again.
In Visual Studio select Tools > NuGet Package Manager > Package Manager Console. Select EmployeeManagerApp and run:

    Get-Migration
    Update-Database

If Employees already exists, first verify InitialCreate is marked applied. If it is missing from the database history, stop and verify the database connection before updating. A new empty database will receive both migrations. The second migration creates only dbo.Equipment.

## Local checks to perform
Press F5 with the https profile. Click Equipment or visit https://localhost:7246/Equipment.
1. Check blank names/categories and prices 0 and 500001 are rejected. Prices 1 and 500000 are valid.
2. Create Monitor / Display / 7500 and Keyboard / Peripheral / 850.
3. Edit Monitor to 7200.50. Cancel a Keyboard deletion, verify both remain, then confirm deletion of Keyboard.
4. Refresh. In SSMS connect to (localdb)\MSSQLLocalDB with Windows authentication. Run:

    SELECT Id, ItemName, Category, Price FROM EmployeeManagerDB.dbo.Equipment ORDER BY Id;

Check the remaining Monitor row matches the web page including ID and price. Capture both windows side by side. Replace the evidence placeholder in the Word file, rename with your surname and export one page as PDF.
5. Review Git Changes, exclude secrets and build output, commit with "Added Equipment CRUD module using AI-assisted workflow" and push to your public course repository. Submit its URL and the PDF via the course form.
