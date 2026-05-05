# Kias Kar Kompany

## Project Description

Kias Kar Kompany is an ASP.NET Core MVC application completed for CLDV6211 ICE Task 2.

The application manages vehicles and manufacturers using full CRUD functionality.

## Features

- View all vehicles
- Add new vehicles
- Edit existing vehicles
- View vehicle details
- Delete vehicles
- View all manufacturers
- Add new manufacturers
- Edit existing manufacturers
- View manufacturer details
- Delete manufacturers
- Link vehicles to manufacturers
- Store data using Entity Framework Core and SQL Server LocalDB
- Run locally on localhost

## Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server LocalDB
- Razor Views
- Bootstrap

## Database Configuration

The connection string is stored in `appsettings.json`.

## How to Run

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Restore NuGet packages.
4. Run the database migration commands:

```powershell
Add-Migration InitialCreate
Update-Database
