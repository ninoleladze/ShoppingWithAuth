# ShoppingWithAuth

[![Build](https://github.com/ninoleladze/ShoppingWithAuth/actions/workflows/build.yml/badge.svg)](https://github.com/ninoleladze/ShoppingWithAuth/actions/workflows/build.yml)

A .NET 8 Web API for a shopping platform with JWT authentication, product catalog, cart management, and order processing.

## Tech Stack

- **Framework:** ASP.NET Core 8 Web API
- **Database:** SQL Server LocalDB + EF Core
- **Auth:** JWT (HS256, 7-day tokens) + BCrypt password hashing
- **Email:** SMTP (Gmail) for verification and password reset

## Features

- **Auth** — register, email verification (6-digit code), login, forgot/reset password, resend verification
- **Products** — paginated list with search, category, and price filters; CRUD (Admin only)
- **Categories** — list (public), create/delete (Admin only)
- **Cart** — add, update quantity, remove, clear; scoped to authenticated user
- **Orders** — checkout from cart, order history, cancel (user), update status (Admin)

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server LocalDB
- A Gmail account with an [App Password](https://myaccount.google.com/apppasswords)

### Configuration

Sensitive values (`Jwt:Key`, `Smtp:Email`, `Smtp:Password`) are kept out of `appsettings.json` and must be set via [user secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets):

```bash
dotnet user-secrets set "Jwt:Key" "<your-secret-key>"
dotnet user-secrets set "Smtp:Email" "<your-gmail>"
dotnet user-secrets set "Smtp:Password" "<your-app-password>"
```

Everything else is already configured in `appsettings.json`. Update the connection string if your LocalDB instance name differs:

```json
"ConnectionStrings": {
  "Default": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ShoppinWithAuth_DB;Integrated Security=True"
}
```

### Run

```bash
# Apply migrations
dotnet ef database update --project ShoppingWithAuth

# Start the API
dotnet run --project ShoppingWithAuth
```

Swagger UI available at `https://localhost:<port>/swagger`.

## API Endpoints

### Auth — `/api/users`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/register` | Public | Register new user |
| POST | `/login` | Public | Login, returns JWT |
| PUT | `/verify-email` | Public | Verify email with code, returns JWT |
| POST | `/resend-verification/{email}` | Public | Resend verification code |
| POST | `/forgot-password/{email}` | Public | Send password reset code |
| PUT | `/reset-password` | Public | Reset password with code |

### Products — `/api/products`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | Public | List products (`search`, `categoryId`, `minPrice`, `maxPrice`, `page`, `pageSize`) |
| GET | `/{id}` | Public | Get product by id |
| POST | `/` | Admin | Create product |
| PUT | `/{id}` | Admin | Update product |
| DELETE | `/{id}` | Admin | Soft-delete product |

### Categories — `/api/categories`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | Public | List all categories |
| POST | `/` | Admin | Create category |
| DELETE | `/{id}` | Admin | Soft-delete category |

### Cart — `/api/cart`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | User | Get current cart |
| POST | `/` | User | Add item to cart |
| PUT | `/{cartItemId}` | User | Update item quantity |
| DELETE | `/{cartItemId}` | User | Remove item |
| DELETE | `/` | User | Clear cart |

### Orders — `/api/orders`

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/checkout` | User | Checkout cart into order |
| GET | `/` | User | List user's orders |
| GET | `/{id}` | User | Get order by id |
| PUT | `/{id}/cancel` | User | Cancel pending order (restores stock) |
| PUT | `/{id}/status` | Admin | Update order status |

**Order statuses:** `Pending` → `Processing` → `Shipped` → `Delivered` / `Cancelled`

## Project Structure

```
ShoppingWithAuth/
  Controllers/      # HTTP endpoints
  Services/         # Business logic (Auth, Cart, Orders, Products)
  Models/           # Entity classes
  DTOs/             # Request shapes
  Data/             # EF Core DbContext
  Common/           # Entity base, Result<T>, SmtpService
  Migrations/       # EF Core migrations
```

## Design Notes

- All entities use soft deletes (`IsDeleted`) with global EF Core query filters.
- Cart items link to orders via `OrderId` (null = active cart, set = checked out).
- Stock is checked at add-to-cart but only **deducted at checkout**.
- Services return `Result<T>` (status code + value/message); controllers forward the status code directly.
