# Apolo Manillas API

REST API for Apolo Manillas e-commerce platform | .NET 10 + JWT + SQL Server

## Tech Stack

- **Framework:** .NET 10 Web API
- **Database:** Azure SQL Server + Entity Framework Core
- **Authentication:** JWT Bearer Tokens
- **Password Hashing:** BCrypt
- **Documentation:** Swagger / OpenAPI
- **Hosting:** Azure App Service

## Project Structure

```
ApoloManillas.API/
├── Controllers/
│   ├── AuthController.cs       # Login + JWT generation
│   └── ProductsController.cs  # CRUD endpoints
├── Data/
│   ├── AppDbContext.cs         # Entity Framework context
│   └── DbSeeder.cs            # Admin user seed
├── DTOs/
│   ├── LoginDto.cs
│   └── ProductDto.cs
├── Models/
│   ├── Product.cs
│   └── User.cs
└── Migrations/
```

## API Endpoints

### Auth
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/auth/login` | Login and get JWT token | Public |

### Products
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/products` | Get all active products | Public |
| GET | `/api/products/{id}` | Get product by ID | Public |
| POST | `/api/products` | Create a new product | Admin |
| PUT | `/api/products/{id}` | Update a product | Admin |
| DELETE | `/api/products/{id}` | Delete a product | Admin |

## Getting Started

### Prerequisites

- .NET 10 SDK
- Azure SQL Server database

### Setup

1. Clone the repository
   ```bash
   git clone https://github.com/TU_USUARIO/apolo-manillas-api.git
   cd apolo-manillas-api/ApoloManillas.API
   ```

2. Configure `appsettings.json`
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "your_azure_sql_connection_string"
     },
     "JwtSettings": {
       "SecretKey": "your_secret_key_min_32_characters",
       "Issuer": "ApoloManillasAPI",
       "Audience": "ApoloManillasClient",
       "ExpirationHours": 24
     }
   }
   ```

3. Run migrations
   ```bash
   dotnet ef database update
   ```

4. Start the API
   ```bash
   dotnet run
   ```

5. Open Swagger at `http://localhost:5000/swagger`

## Default Admin Credentials

Default admin credentials are configured during the first run via `DbSeeder.cs`.  
Make sure to update them in production through the database directly.

## Deployment

This API is deployed on **Azure App Service** with CI/CD via GitHub Actions.

Live API: `https://apolo-manillas-api.azurewebsites.net`

## Frontend

The frontend is built with Angular and available at [apolo-manillas.shop](https://apolo-manillas.shop)