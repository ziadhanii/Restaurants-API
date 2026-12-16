# Restaurants API

A RESTful Web API built with **.NET 11**, **Clean Architecture**, **CQRS (MediatR)**, **Entity Framework Core**, and **ASP.NET Core Identity** for managing restaurants, dishes, and user accounts.

---

## Tech Stack

- **Framework:** .NET 11 (`net11.0`) / ASP.NET Core Web API
- **Architecture:** Clean Architecture (`Domain`, `Application`, `Infrastructure`, `API`)
- **CQRS & Mediator:** MediatR
- **ORM & Database:** Entity Framework Core + SQL Server
- **Authentication & Authorization:** ASP.NET Core Identity (`MapIdentityApi<User>()`)
- **Validation:** FluentValidation
- **Object Mapping:** AutoMapper
- **Logging:** Serilog (`Serilog.AspNetCore`)
- **API Documentation:** Swashbuckle (Swagger UI) & OpenAPI

---

## Solution Structure

```text
Restaurants.sln
├── Restaurants.Domain          # Core entities, domain exceptions, and repository interfaces
├── Restaurants.Application     # CQRS commands/queries, DTOs, AutoMapper profiles, validators, user context
├── Restaurants.Infrastructure  # EF Core DbContext, migrations, repositories, data seeders
└── Restaurants.API             # Controllers, middlewares, DI extensions, Program.cs, appsettings
```

### Layer Responsibilities

- **Restaurants.Domain**
  - **Entities:** `Restaurant`, `Dish`, `Address`, `User` (extends `IdentityUser`)
  - **Exceptions:** `NotFoundException`
  - **Repository Interfaces:** `IRestaurantsRepository`, `IDishesRepository`
- **Restaurants.Application**
  - **Restaurants:** `CreateRestaurant`, `UpdateRestaurant`, `DeleteRestaurant`, `GetAllRestaurants`, `GetRestaurantById`, `RestaurantDto`, `RestaurantProfile`
  - **Dishes:** `CreateDish`, `DeleteDishesForResturant`, `GetAllDishesByRestaurant`, `GetDishByIdForRestaurant`, `DishDto`, `DishesProfile`
  - **Users:** `UpdateUserDetailsCommand`, `CurrentUser`, `IUserContext`, `UserContext`
- **Restaurants.Infrastructure**
  - **Persistence:** `RestaurantsDbContext` (`IdentityDbContext<User>`)
  - **Migrations:** `InitialCreate`, `AddIdentity`, `ExtendUserEntity`
  - **Repositories:** `RestaurantsRepository`, `DishesRepository`
  - **Seeders:** `IRestaurantSeeder`, `RestaurantSeeder`
- **Restaurants.API**
  - **Controllers:** `RestaurantsController`, `DishesController`, `IdentityController`
  - **Middlewares:** `ErrorHandlingMiddleware`, `RequestTimeLoggingMiddleware`
  - **Extensions:** `WebApplicationBuilderExtensions`

---

## API Endpoints

### Restaurants (`/api/restaurants`)
| Method | Route | Description |
| :--- | :--- | :--- |
| `GET` | `/api/restaurants` | Get all restaurants |
| `GET` | `/api/restaurants/{id}` | Get a restaurant by ID |
| `POST` | `/api/restaurants` | Create a new restaurant |
| `PATCH` | `/api/restaurants/{id}` | Update an existing restaurant |
| `DELETE` | `/api/restaurants/{id}` | Delete a restaurant |

### Dishes (`/api/restaurants/{restaurantId}/dishes`)
| Method | Route | Description |
| :--- | :--- | :--- |
| `GET` | `/api/restaurants/{restaurantId}/dishes` | Get all dishes for a restaurant |
| `GET` | `/api/restaurants/{restaurantId}/dishes/{dishId}` | Get a specific dish for a restaurant |
| `POST` | `/api/restaurants/{restaurantId}/dishes` | Create a new dish for a restaurant |
| `DELETE` | `/api/restaurants/{restaurantId}/dishes` | Delete all dishes for a restaurant |

### Identity (`/api/identity`)
- Built-in ASP.NET Core Identity endpoints mapped via `MapIdentityApi<User>()` (`/register`, `/login`, `/refresh`, etc.)
- `PATCH /api/identity/user` — Update authenticated user details (`DateOfBirth`, `Nationality`) `[Authorize]`

---

## Middlewares

- **`ErrorHandlingMiddleware`**: Global exception handler that catches `NotFoundException` (returns `404 Not Found`) and unhandled exceptions (returns `500 Internal Server Error`), logging errors via Serilog.
- **`RequestTimeLoggingMiddleware`**: Measures request execution time and logs a warning for requests taking longer than 4 seconds.

---

## Getting Started

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download) (`11.0.x`)
- SQL Server (LocalDB or SQL Server instance)

### Setup & Run

1. **Configure the database connection string** in `Restaurants.API/appsettings.Development.json` (or `appsettings.json`):
   ```json
   "ConnectionStrings": {
     "RestaurantsDb": "Server=(localdb)\\mssqllocaldb;Database=RestaurantsDb;Trusted_Connection=True;"
   }
   ```

2. **Apply EF Core Migrations** (from the solution root):
   ```bash
   dotnet ef database update --project Restaurants.Infrastructure --startup-project Restaurants.API
   ```

3. **Build & Run the API**:
   ```bash
   dotnet build
   dotnet run --project Restaurants.API
   ```

4. **Open Swagger UI**:
   Navigate to the application root URL (e.g., `https://localhost:<port>/` or `http://localhost:<port>/`). Swagger UI is served at `/` (`RoutePrefix = string.Empty`).
