<!--
STEP 1: In the status table near the top of README.md, add this row under "05 - Web API":

| Final Project - Expense Tracker API | Done |

STEP 2: Paste everything below this comment at the very END of README.md.
-->

## Final Project - Expense Tracker API

The final version of the project, in the folder `FinalProject_ExpenseTracker`. It is a secure, multi-user Web API: each user registers, logs in, and manages only their own expenses and categories.

### What it demonstrates

- ASP.NET Core Web API (.NET 10) with SQL Server and Entity Framework Core
- Three entities with relationships: `User`, `Category`, `Expense`
- Layered architecture: Controller -> Service -> Repository -> EF Core -> SQL Server
- Dependency injection, DTOs and validation
- Registration, login and secure password handling (PBKDF2 hash with a random salt)
- Authentication with JWT tokens and authorization with `[Authorize]` and roles
- Ownership: a user can only see and change their own data
- Filtering, joining and aggregation, both in the API (report endpoint) and in SQL queries
- Swagger with an Authorize button for the token

### Architecture

```
Client or Swagger
  -> Controllers      (Controllers/)     receive the request, read the user from the token, return a status code
  -> Services         (Application/)     business rules, validation, ownership checks
  -> Repositories     (Infrastructure/)  database access with EF Core (LINQ queries)
  -> AppDbContext     (Infrastructure/)  tables, keys and relationships
  -> SQL Server       ExpenseTrackerFinalDb
```

- `Domain/` holds the entities. Each one checks its own rules in its constructor (for example, an amount must be greater than zero).
- `Dtos/` holds what goes in and out of the API. Responses never contain `OwnerId`, password hashes or salts.
- Controllers contain no SQL and no business rules.
- Every class is registered in `Program.cs` (`AddScoped`, `AddDbContext`) and receives what it needs through its constructor.
- The connection string and the JWT settings are in `appsettings.json`, not in the code.

### Database

| Table | Columns | Keys and rules |
|---|---|---|
| Users | Id, Username, PasswordHash, PasswordSalt, Role | PK `Id`; `Username` unique; `Role` is "User" or "Admin" |
| Categories | Id, OwnerId, Name | PK `Id`; FK `OwnerId` -> Users (cascade); `(OwnerId, Name)` unique |
| Expenses | Id, OwnerId, CategoryId, Description, Amount, Date | PK `Id`; FK `OwnerId` -> Users (cascade); FK `CategoryId` -> Categories (optional, restrict) |

Relationships:
- One user has many categories.
- One user has many expenses.
- One category has many expenses. A category that still has expenses cannot be deleted.

Migrations: `InitialCreate` and `AddUserRole`.

### Endpoints

| Method | Address | What it does | Access | Success code |
|---|---|---|---|---|
| POST | `/api/auth/register` | Create an account (role "User") | Anyone | 201 |
| POST | `/api/auth/login` | Log in, returns a JWT token | Anyone | 200 |
| GET | `/api/expenses` | My expenses. Optional filters: `categoryId`, `from`, `to` | Logged in | 200 |
| GET | `/api/expenses/{id}` | One of my expenses | Logged in | 200 |
| POST | `/api/expenses` | Add an expense (optional `date` and `categoryId`) | Logged in | 201 |
| PUT | `/api/expenses/{id}` | Change description, amount and category | Logged in | 200 |
| DELETE | `/api/expenses/{id}` | Delete an expense | Logged in | 204 |
| GET | `/api/categories` | My categories | Logged in | 200 |
| GET | `/api/categories/{id}` | One of my categories | Logged in | 200 |
| POST | `/api/categories` | Add a category | Logged in | 201 |
| DELETE | `/api/categories/{id}` | Delete an unused category | Logged in | 204 |
| GET | `/api/reports/by-category` | Total spent per category. Optional `from`, `to` | Logged in | 200 |
| GET | `/api/admin/users` | List all users (no password data) | Admin only | 200 |

### Status codes

| Code | When |
|---|---|
| 200 OK | A successful read, login or update |
| 201 Created | A new user, expense or category |
| 204 No Content | A successful delete |
| 400 Bad Request | Invalid input: empty description, amount of 0 or less, future date, duplicate username or category name, short password, `from` after `to`, a category that is not yours, deleting a category that still has expenses |
| 401 Unauthorized | No token, an invalid or expired token, or a wrong username or password at login |
| 403 Forbidden | A logged-in normal user calls the admin endpoint |
| 404 Not Found | The item does not exist, **or it belongs to another user** (the API does not reveal that it exists) |

### Security

- Passwords are never stored. `PasswordHasher` uses PBKDF2 with SHA-256, 100,000 iterations and a random 16-byte salt per user. Passwords are compared with a constant-time comparison.
- Login returns a JWT token signed with HMAC SHA-256. It holds the user's Id, name and role and is valid for 60 minutes.
- The current user's Id is always read from the token (`ClaimTypes.NameIdentifier`), never from the address. This fixes the Milestone 05 limitation, where anyone could change the number in the address.
- Login answers "Wrong username or password" in both cases, so it does not reveal which usernames exist.
- Registration always creates role "User". An admin can only be made directly in the database.

### What changed from Milestone 05

- **Security:** the address changed from `/api/users/{userId}/expenses` to `/api/expenses`. The user now comes from the login token, so one user can no longer read or change another user's data.
- **Authentication:** added `AuthController`, `TokenService`, and a new `AuthService` for registration and login with JWT tokens.
- **Authorization:** `[Authorize]` protects the expense, category and report endpoints. `[Authorize(Roles = "Admin")]` protects the admin endpoint, which gives the 401 and 403 codes.
- **Third entity:** `Category`, with its own repository, service, DTOs and controller. An expense can belong to one of the user's own categories.
- **New column:** `Role` on `Users` (migration `AddUserRole`).
- **New database:** `ExpenseTrackerFinalDb`, separate from the milestone database, so the milestones keep working.
- **Expenses:** creating one now accepts an optional date and category, and the list can be filtered by category and date range.
- **Report:** a new endpoint that groups expenses by category with a LEFT JOIN, GROUP BY, COUNT and SUM.
- **Configuration:** the connection string moved from `AppDbContext` into `appsettings.json`.
- **Swagger:** an Authorize button, and lock icons on the protected endpoints.

### How the project evolved

| Milestone | Main step forward |
|---|---|
| 01 - Basic Console | One program, data kept only in memory |
| 02 - OOP | Classes with their own rules, data saved to a file |
| 03 - Layered Console | Layers (Domain, Application, Infrastructure, Presentation) and multiple users with hashed passwords |
| 04 - Database | SQL Server with EF Core, migrations, primary and foreign keys |
| 05 - Web API | ASP.NET Core controllers, DTOs, validation, Swagger |
| Final Project | Login with tokens, authorization and roles, ownership from the token, a third entity, filtering and reports |

### Backend concepts added

Authentication with JWT bearer tokens, authorization with roles, claims and the current user, ownership checks, password hashing with PBKDF2, configuration in `appsettings.json`, and an OpenAPI security scheme in Swagger.

### Database concepts added

A third table and a second relationship to `Users`, an optional foreign key with restrict delete, a composite unique index `(OwnerId, Name)`, a schema change through a new migration, and a LEFT JOIN with GROUP BY in the report.

### Sample data and SQL queries

The folder `FinalProject_ExpenseTracker/SampleData` contains:

- `SAMPLE-ACCOUNTS.md`: the test accounts (three normal users and one admin) and how the admin was created.
- `seed-sample-data.ps1`: fills the database with realistic data **through the API**, so every password is hashed correctly. It is safe to run twice.
- `DefenseQueries.sql`: SQL queries showing filtering (WHERE), joining (JOIN and LEFT JOIN), aggregation (GROUP BY, COUNT, SUM, AVG, HAVING), and the foreign keys.

### How to run

1. Open `Milestone01_BasicConsole.slnx` in Visual Studio. SQL Server LocalDB must be installed.
2. Right-click `FinalProject_ExpenseTracker` and choose Set as Startup Project.
3. Create the database: open the Package Manager Console (Tools -> NuGet Package Manager), set Default project to `FinalProject_ExpenseTracker`, and run `Update-Database`.
4. Press Ctrl+F5.
5. Open `http://localhost:5059/swagger`. The address is printed in the console window when the API starts.
6. Optional, to add sample data: in PowerShell, go to the `SampleData` folder and run `.\seed-sample-data.ps1`. To create the admin, register a user called `admin` in Swagger and run the SQL in `SAMPLE-ACCOUNTS.md`.

To try a protected endpoint:

1. Run `POST /api/auth/login` and copy the `token` from the answer.
2. Click **Authorize** at the top of Swagger, paste the token, click Authorize, then Close.
3. All requests now send the token. To see 401, click Authorize again and then Logout.

### Known limitations

- The JWT signing key is in `appsettings.json` so the project runs straight after cloning. In a real deployment it would be kept in an environment variable or a secrets store, never in the repository.
- There is no refresh token. After 60 minutes the user logs in again.
- An admin can only list users. There are no endpoints to change roles or delete users.
- Categories cannot be renamed, only created and deleted.
- There are no automated tests. Every endpoint and status code was tested by hand in Swagger and with scripted HTTP requests.

### Packages

- `Microsoft.EntityFrameworkCore.SqlServer` and `Microsoft.EntityFrameworkCore.Tools`, version 10.0.14 (set by hand, as in Milestone 04).
- `Microsoft.AspNetCore.Authentication.JwtBearer`, version 10.0.14, to check the login tokens.
- `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore.SwaggerUI`, for the OpenAPI document and the Swagger page.
- `System.Security.Cryptography.Pkcs`, version 10.0.14, installed directly for the same security reason as in Milestone 04.
