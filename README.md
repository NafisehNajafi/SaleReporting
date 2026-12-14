# Sales Reporting & Data Entry Portal

A web portal for **data entry and reporting**, built with **ASP.NET Core Razor Pages (C# / .NET 8)**,
**Entity Framework Core** and **Microsoft SQL Server (T-SQL)**. It reflects the kind of
business system I built during 16 years of software development in Iran — order entry,
stock control and sales reporting — refreshed with current .NET tooling.

## Features
- **Dashboard** with product/customer/order counts, total revenue and low-stock alerts
- **Data entry**: add products (unique SKU, price, stock) and customers with validation
- **Order entry**: create orders that validate and decrement stock inside a database transaction
- **Reports**: sales by product and low-stock report; equivalent hand-written **T-SQL**
  (including a stored procedure) in [`sql/reporting-queries.sql`](sql/reporting-queries.sql)

## Tech stack
C# · ASP.NET Core Razor Pages · Entity Framework Core · SQL Server / T-SQL · HTML/CSS

## Getting started
1. Install the .NET 8 SDK and SQL Server (or SQL Server Express / LocalDB).
2. Update `ConnectionStrings:DefaultConnection` in `appsettings.json`.
3. Create the database:
   ```
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
4. Run the portal:
   ```
   dotnet run
   ```
5. Open the URL shown in the console (for example `https://localhost:5001`).

## About the author
Nafiseh Najafi — software developer with 16 years of experience in C#/.NET
(.NET Core, WinForms, Web Forms) and SQL Server/T-SQL, plus SAP ERP sales/stock
data and Excel reporting. MSc International Business with Data Analytics
(Ulster University). Based in Birmingham, UK.
