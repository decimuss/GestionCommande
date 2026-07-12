# EMarketApp

A **.NET 8 console application** for a market/store management system, built with **Entity Framework Core** and **SQL Server**. The data model covers products, customers, employees, and orders, though the console UI currently exposes full CRUD only for **products**.

## Tech Stack

- **.NET 8 / C# console app** (async/await)
- **Entity Framework Core 8** + **SQL Server** — data access and migrations
- **Microsoft.Extensions.DependencyInjection / Configuration** — DI container and config setup
- **Docker** — a `Dockerfile` is included for containerized builds/runs

## Architecture

The solution (`EMarketApp.sln`) consists of two projects:

| Project | Purpose |
|---|---|
| `EMarketApp.DAL` | Data Access Layer: models (`Product`, `Customer`, `Employee`, `Order`, `OrderDetail`), `AppDbContext`, `ProductRepository`, and EF Core migrations |
| `EMarketApp.UI` | Console application entry point, DI setup, and the interactive product menu (`MenuOperation.cs`) |

## Data Model

All entities extend `BaseEntity` (`Id`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted` — supports soft deletes):

- **Product** — `Name`, `Description`, `Price`, `StockQuantity`, `Category`, `Barcode`, `IsActive`
- **Customer** — `FirstName`, `LastName`, `Email`, `PhoneNumber`, `Address`, `IsActive`, `LoyaltyPoints`
- **Employee** — `FirstName`, `LastName`, `Email`, `PhoneNumber`, `JobTitle`, `Department`, `HireDate`, `Salary`, `IsActive`
- **Order** — `OrderNumber`, linked `Customer` and optional `Employee`, `OrderDate`, `Total`, `PaymentMethod`, list of `OrderDetail` items
- **OrderDetail** — `ProductId`, `Quantity`, `UnitPrice`, `Discount`, computed `TotalPrice`

Relationships are configured in `AppDbContext` (e.g. `Order` → `Customer` restricted delete, `Order` → `Employee` set-null on delete, `OrderDetail` → `Order` cascade delete, `OrderDetail` → `Product` restricted delete).

## Features (Console Menu)

The current UI implements a **Product Menu** with:

1. List products
2. Add product
3. Update product
4. Delete product (soft delete — sets `IsDeleted = true` rather than removing the row)
5. Exit

> Customer, Employee, and Order entities and relationships already exist in the data model and database schema, but no corresponding menu/repository logic is wired up in the UI yet.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB / Express / full edition), or Docker if running the container

## Getting Started

1. **Clone the repository:**

   ```bash
   git clone https://github.com/Leyla-Agabalayeva/EMarketApp.git
   cd EMarketApp
   ```

2. **Configure the database connection.**

   ⚠️ Note: the connection string is currently hardcoded directly in `EMarketApp.UI/Program.cs` rather than being read from `appsettings.json` (which also contains a copy of the same string but isn't actually loaded). Update the connection string in `Program.cs` to point to your own SQL Server instance:

   ```
   Data Source=YOUR_SERVER;Initial Catalog=MarketDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False
   ```

3. **Apply the database migrations:**

   ```bash
   dotnet ef database update --project EMarketApp.DAL --startup-project EMarketApp.UI
   ```

4. **Run the app:**

   ```bash
   cd EMarketApp.UI
   dotnet run
   ```

5. **(Optional) Run with Docker:**

   ```bash
   docker build -f EMarketApp.UI/Dockerfile -t emarketapp .
   docker run -it emarketapp
   ```

6. Use the on-screen numeric menu to list, add, update, or delete products.

## Project Structure

```
EMarketApp/
├── EMarketApp.DAL/   # Models, AppDbContext, ProductRepository, migrations
├── EMarketApp.UI/     # Console app: DI setup, product menu, Dockerfile
└── EMarketApp.sln     # Solution file
```

## Roadmap

- Wire up repositories and menus for Customers, Employees, and Orders
- Load the connection string from `appsettings.json` instead of hardcoding it in `Program.cs`

## Author

[Leyla Agabalayeva](https://github.com/Leyla-Agabalayeva)
