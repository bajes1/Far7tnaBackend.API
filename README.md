# Far7tnaBackend.Api (Single Project) — v3

## What's New
- Unified **ApiResponse** / **PagedResponse** envelopes.
- **Search + Pagination + Sorting** endpoints for Products, Vendors, Services.
- **ErrorHandlingMiddleware** for consistent 500 errors.
- **FluentValidation** wired for all DTOs.

## Endpoints
### Auth
- `POST /api/auth/register` → `{ fullName, email, phone, password, role }` → `{ token, fullName, email, role }`
- `POST /api/auth/login` → `{ email, password }` → `{ token, ... }`

### Vendors
- `GET /api/vendor`
- `GET /api/vendor/{id}`
- `POST /api/vendor` *(Admin)*
- `PUT /api/vendor/{id}` *(Admin)*
- `DELETE /api/vendor/{id}` *(Admin)*
- `GET /api/vendor/search?query=studio&page=1&pageSize=10&sortBy=name&sortDir=asc`

### Products
- `GET /api/product`
- `GET /api/product/{id}`
- `POST /api/product` *(Admin|Vendor)*
- `PUT /api/product/{id}` *(Admin|Vendor)*
- `DELETE /api/product/{id}` *(Admin|Vendor)*
- `GET /api/product/search?query=ring&page=1&pageSize=20&sortBy=price&sortDir=asc`

### Services
- `GET /api/service`
- `GET /api/service/{id}`
- `POST /api/service`
- `PUT /api/service/{id}`
- `DELETE /api/service/{id}`
- `GET /api/service/search?query=hall&page=1&pageSize=10&sortBy=createdAt&sortDir=desc`

## Auth Usage
- Set `Jwt:Key` in `appsettings.json`.
- Use header: `Authorization: Bearer <token>`.

## DB
- Update `ConnectionStrings:Default` then run `init.sql` (or EF Migrations later).

## Run
```bash
dotnet restore
dotnet run
# Swagger: http://localhost:5000/swagger
```
