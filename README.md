# Restaurants API

A Clean Architecture RESTful API for managing restaurants and dishes, built with ASP.NET Core (.NET 10), Entity Framework Core, and SQL Server.

## Technologies Used

- **.NET 10** (`net10.0`) & **ASP.NET Core Web API**
- **Entity Framework Core** (`Microsoft.EntityFrameworkCore.SqlServer`)
- **ASP.NET Core Identity** (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`)
- **MediatR** (CQRS pattern)
- **AutoMapper**
- **FluentValidation**
- **Serilog** (`Serilog.AspNetCore`)
- **Swagger / Swashbuckle** (`Swashbuckle.AspNetCore`, `Microsoft.AspNetCore.OpenApi`)

## Project Structure

- `Restaurants.Domain` — Core domain entities and Identity models
- `Restaurants.Application` — Application logic, CQRS commands/queries, DTOs, validators, and mappings
- `Restaurants.Infrastructure` — EF Core DbContext, SQL Server configuration, and migrations
- `Restaurants.API` — ASP.NET Core Web API controllers, middleware, and startup configuration

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/ziadhanii/Restaurants-API.git
   cd Restaurants-API
   ```
2. Configure your SQL Server connection string in `Restaurants.API/appsettings.json` (or `appsettings.Development.json`).
3. Apply EF Core migrations:
   ```bash
   dotnet ef database update --project Restaurants.Infrastructure --startup-project Restaurants.API
   ```
4. Run the API:
   ```bash
   dotnet run --project Restaurants.API
   ```
