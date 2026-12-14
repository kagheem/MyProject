# Expense Tracker

## Project idea

A personal expense tracker. The user records what they spent money on and how much. The same idea is rebuilt in five milestones during the semester. It starts as a simple console app and ends as a web API backed by a database. This is topic 5 (Expense Tracker) from the teacher's list of project topics.

## Milestones

| Milestone | Status |
|---|---|
| 01 - Basic Console | Done |
| 02 - OOP | Done |
| 03 - Layered Console | Done |
| 04 - Database | Done |
| 05 - Web API | Done |
| Final Project - Expense Tracker API | Done |

All milestones and the final project are separate projects in one solution. Each one runs on its own and does not use code from the others.

## Milestone 01 - Basic Console

### What it demonstrates

- A console menu (Add, List, Find, Delete, Exit) that repeats until the user exits
- Variables and basic types (`string`, `decimal`, `int`, `bool`)
- Conditions (`if` / `else if` / `else`)
- Loops (`while` for the menu, `for` for going through the lists)
- Methods (`AddExpense`, `ListExpenses`, `FindExpense`, `DeleteExpense`, `SaveData`, `LoadData`)
- Collections: two `List<T>` lists, one for descriptions and one for amounts
- Input checks, using `TryParse` so wrong input does not crash the app
- JSON file persistence, so data is kept after the app closes

### Backend concepts added

Methods, collections, input handling, and file reading and writing.

### Database concepts added

None yet. Data is saved in two JSON files.

### Known limitation

Descriptions and amounts live in two separate lists and two separate files, linked only by their position. If one list changes without the other, the data no longer matches. Delete works by position, so the numbers shift after every delete. Milestone 02 fixes this.

### How to run

1. Open `Milestone01_BasicConsole.slnx` in Visual Studio.
2. In Solution Explorer, right-click `Milestone01_BasicConsole` and choose Set as Startup Project.
3. Press F5.
4. Use the menu by typing a number and pressing Enter.

The data files `descriptions.json` and `amounts.json` are created in the `bin` folder of the project.

## Milestone 02 - OOP and Persistence

### What it demonstrates

- A domain class, `Expense`, with the properties `Id`, `Description`, `Amount` and `Date`
- Objects: each expense is one `Expense` object, and the app keeps a single `List<Expense>`
- A constructor that creates a complete expense in one step
- Encapsulation: the properties can be read from outside the class but not changed, so an `Expense` cannot be altered after it is created
- Validation inside the class: an empty description or an amount of zero or less is rejected, so an invalid `Expense` cannot exist
- Exceptions: `ArgumentException` is thrown by the constructor and caught by the menu code, which prints a clear message
- `ToString()` to control how an expense is printed
- JSON persistence of the whole list in one file, `expenses.json`

### What changed from Milestone 01

- The two parallel lists became one list of `Expense` objects, so a description can no longer separate from its amount.
- The two JSON files became one.
- Delete now works by a permanent `Id` instead of a list position. A new `Id` is the highest existing `Id` plus one.
- Validation moved out of the menu code into the `Expense` class, so the rules are written once.
- Each expense now stores the date it was added.
- `for` loops with an index became `foreach` loops.

### Backend concepts added

Classes, objects, properties, constructors, encapsulation, validation in the domain model, exceptions (`throw`, `try` / `catch`), and `foreach`.

### Database concepts added

None yet. Data is saved in one JSON file. The `Id` field prepares the model for a database primary key in Milestone 04.

### Known limitation

The menu code, the saving code and the business rules all sit in one `Program.cs`. There is only one user. Milestone 03 separates the code into layers and adds users.

### How to run

1. Open `Milestone01_BasicConsole.slnx` in Visual Studio.
2. In Solution Explorer, right-click `Milestone02_OOP` and choose Set as Startup Project.
3. Press F5.

The data file `expenses.json` is created in the `bin` folder of the project.

## Milestone 03 - Layered Multi-user Console Application

### What it demonstrates

- Four layers, each in its own folder:
  - `Domain`: the `User` and `Expense` classes. They only describe data.
  - `Infrastructure`: `UserRepository` and `ExpenseRepository`. They are the only classes that read and write files.
  - `Application`: `AuthService`, `ExpenseService` and `PasswordHasher`. They contain the rules.
  - `Presentation`: `ConsoleApp`. It is the only class that prints to the console and reads input.
- Rule: each layer talks only to the layer below it. The menus never touch a repository, and the services never print anything.
- Users: register, login, logout, and a `CurrentUser` that remembers who is logged in
- Password security: passwords are never saved. Each user gets a random salt, and only a hash (PBKDF2 with SHA-256) and the salt are stored.
- Validation rules in the services: username at least 3 characters, password at least 6 characters, username must be unique
- Owner-specific data: every `Expense` has an `OwnerId`. A user can only list, find and delete their own expenses.
- Ownership check on delete: deleting another user's expense gives the same error as deleting an expense that does not exist, so the app does not reveal that it exists.
- Dependency injection by hand: each class receives the helpers it needs in its constructor, and `Program.cs` builds everything from the bottom layer up.

### What changed from Milestone 02

- One `Program.cs` was split into four layers.
- A `User` class was added, and `Expense` gained an `OwnerId`.
- Menu code, rules and file code are now in separate classes.
- Two JSON files are used: `users.json` and `expenses.json`.
- The app starts with a Register / Login menu and shows the expense menu only after login.

### Backend concepts added

Layered architecture, separation of concerns, repository pattern, service layer, dependency injection through constructors, password hashing and salting, authentication, ownership-based authorization, and the `private` / `readonly` keywords.

### Database concepts added

None yet. Data is still saved in JSON files. `OwnerId` is the same idea as a foreign key, and it prepares the link between users and expenses for Milestone 04.

### Known limitation

JSON files are not a real database. They are rewritten completely after every change, they cannot be queried, and the app cannot enforce relationships between the data. Milestone 04 replaces the Infrastructure layer with a relational database.

### How to run

1. Open `Milestone01_BasicConsole.slnx` in Visual Studio.
2. In Solution Explorer, right-click `Milestone03_LayeredConsole` and choose Set as Startup Project.
3. Press F5.
4. Register a user, log in, and use the expense menu.

The data files `users.json` and `expenses.json` are created in the `bin` folder of the project.

## Milestone 04 - Database Application

### What it demonstrates

- A relational database: SQL Server (LocalDB), database name `ExpenseTrackerDb`
- Two tables that match the project domain:
  - `Users`: `Id` (primary key), `Username` (unique), `PasswordHash`, `PasswordSalt`
  - `Expenses`: `Id` (primary key), `OwnerId` (foreign key to `Users.Id`), `Description`, `Amount`, `Date`
- A one-to-many relationship: one user has many expenses. The database enforces it, so an expense cannot point to a user that does not exist. If a user is deleted, their expenses are deleted with them (cascade).
- Entity Framework Core for persistence. `AppDbContext` describes the tables, the keys and the relationship in C#.
- One EF Core migration, `InitialCreate`, which creates the tables from the code. The migration files are in the `Migrations` folder.
- A unique index on `Username`, so the database itself refuses duplicate usernames in addition to the check in `AuthService`.
- Money stored with two decimal places (`decimal(18,2)`).
- Basic SQL queries related to the application (see below).

### What changed from Milestone 03

- The two JSON files were replaced by two database tables.
- Only the `Infrastructure` layer changed: `UserRepository` and `ExpenseRepository` now use `AppDbContext` instead of reading and writing files, and `AppDbContext` was added. `Program.cs` creates the context and hands it to the repositories.
- The `Application` and `Presentation` layers, and the `User` and `Expense` classes, were not changed. This shows what the layers are for: only the storage code had to change.
- Ids are now created by the database (identity columns) instead of by the app.
- The repositories keep the same method names as before, so the services did not need any edits.

### Backend concepts added

Entity Framework Core, `DbContext` and `DbSet`, LINQ queries that EF Core turns into SQL, migrations, and a connection string.

### Database concepts added

Tables, rows and columns, primary keys, foreign keys, a one-to-many relationship, a unique index, identity columns, cascade delete, and SQL queries with JOIN, WHERE and GROUP BY.

### SQL queries related to the application

All expenses with the name of the user who owns them (JOIN):

```sql
SELECT u.Username, e.Description, e.Amount, e.Date
FROM Expenses e
JOIN Users u ON e.OwnerId = u.Id
ORDER BY e.Date;
```

Number of expenses and total spent per user (GROUP BY with aggregation):

```sql
SELECT u.Username, COUNT(*) AS ExpenseCount, SUM(e.Amount) AS TotalSpent
FROM Users u
JOIN Expenses e ON e.OwnerId = u.Id
GROUP BY u.Username;
```

One user's expenses above a given amount (filtering). This is the same question that `GetByOwner` asks, and EF Core generates a similar `WHERE OwnerId = ...` query:

```sql
SELECT * FROM Expenses
WHERE OwnerId = 1 AND Amount > 100;
```

### Known limitation

The app is still a console application. Only one person can use it at a time, on one computer. Milestone 05 puts a Web API in front of the same data so other programs can use it.

### How to run

1. Open `Milestone01_BasicConsole.slnx` in Visual Studio. SQL Server LocalDB must be installed. It comes with the Visual Studio data workload.
2. Right-click `Milestone04_Database` and choose Set as Startup Project.
3. Open Tools, NuGet Package Manager, Package Manager Console. Set Default project to `Milestone04_Database`.
4. Run `Update-Database`. This applies the migration and creates the database `ExpenseTrackerDb` with its two tables.
5. Press F5. Register a user, log in, and use the expense menu.

The database is not part of the repository, only the migration is. Running `Update-Database` creates it on any computer.

### Packages

- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `System.Security.Cryptography.Pkcs`, installed at a newer version because the version that came with the SQL Server package had known security vulnerabilities

## Milestone 05 - Basic Web API

### What it demonstrates

- An ASP.NET Core Web API with controllers (.NET 10)
- Endpoints for the main entity, `Expense`, under `api/users/{userId}/expenses`:

| Method | Address | What it does | Success code |
|---|---|---|---|
| GET | `/api/users/{userId}/expenses` | List all expenses of one user | 200 OK |
| GET | `/api/users/{userId}/expenses/{id}` | Get one expense | 200 OK |
| POST | `/api/users/{userId}/expenses` | Create an expense | 201 Created |
| PUT | `/api/users/{userId}/expenses/{id}` | Change the description and amount | 200 OK |
| DELETE | `/api/users/{userId}/expenses/{id}` | Delete an expense | 204 No Content |

- DTOs (Data Transfer Objects), which describe what goes into and out of the API:
  - `CreateExpenseDto` and `UpdateExpenseDto`: only `Description` and `Amount`. The client can never send an `Id`, an `OwnerId` or a `Date`.
  - `ExpenseDto`: what the API returns. It does not contain `OwnerId`.
- Validation in two places: data annotations on the DTOs (`[Required]`, `[StringLength]`, `[Range]`) reject bad input with 400 before any of my code runs, and the `Expense` class checks the same rules as a second safety net.
- Correct HTTP status codes: 200, 201, 204, 400 (invalid input, or a non-numeric id) and 404 (no such expense).
- Ownership: an expense that exists but belongs to another user also returns 404, so the API does not reveal that it exists.
- Swagger / OpenAPI: the built-in OpenAPI document (version 3.0) with the Swagger UI page at `/swagger`, where every endpoint can be tried.
- Dependency injection with ASP.NET: `AddDbContext`, `AddScoped<ExpenseRepository>` and `AddScoped<ExpenseService>` in `Program.cs`. The framework builds each object and gives it the helpers its constructor asks for.
- Controllers contain no SQL and no business rules. They receive the request, call the service, and turn the result into a status code.

### What changed from Milestone 04

- The console menus (`Presentation`) were replaced by a controller. A controller is the new front of the application.
- The `Domain`, `Application` and `Infrastructure` folders were copied from Milestone 04. The database is the same `ExpenseTrackerDb`, so no new migration was needed.
- `ExpenseService` no longer depends on `AuthService`. A web API has no login screen to remember who is using it, so every method now receives the user Id as a parameter.
- `Expense` gained an `Update` method so an expense can be edited. Only `Description` and `Amount` can change. `Id`, `OwnerId` and `Date` stay fixed, so an expense can never be moved to another user.
- `ExpenseRepository` gained an `Update` method.
- `Program.cs` now configures the web application, dependency injection and Swagger instead of building the console app.

### Backend concepts added

ASP.NET Core Web API, controllers and routing, HTTP methods and status codes, DTOs, validation with data annotations, dependency injection with the built-in container, and OpenAPI and Swagger.

### Database concepts added

None new. The same two tables and the same relationship are used. EF Core writes only the columns that changed when an expense is updated.

### Known limitation (temporary)

The user Id is part of the address, for example `/api/users/1/expenses`. This is a temporary shortcut and it is not secure: anyone could type another number and read or change another user's expenses. The API does not check who is calling. The `User` class and `AuthService` from Milestone 03 are not used by the API yet. Authentication with login and tokens, authorization (401 and 403), and a third entity are planned for the final version of the project.

### How to run

1. Open `Milestone01_BasicConsole.slnx` in Visual Studio. SQL Server LocalDB must be installed.
2. Make sure the database exists. If it does not, set `Milestone04_Database` as the startup project, open the Package Manager Console with Default project set to `Milestone04_Database`, and run `Update-Database`.
3. Right-click `Milestone05_WebAPI` and choose Set as Startup Project.
4. Press F5.
5. Open `https://localhost:7172/swagger` in the browser. If the browser warns about the certificate, accept it. It is the local development certificate.
6. In Swagger, open an endpoint, click Try it out, fill in the values and click Execute.

The port numbers are printed in the console window when the API starts.

### Packages

- `Microsoft.EntityFrameworkCore.SqlServer`, version 10.0.14. The newest version targets .NET 11 and is not compatible with .NET 10, so the version was set by hand.
- `Swashbuckle.AspNetCore.SwaggerUI`, for the Swagger page.
- `System.Security.Cryptography.Pkcs`, installed at a newer version for the same security reason as in Milestone 04.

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
- `Microsoft.Bcl.Cryptography`, version 10.0.16, installed directly because the JWT package brings in an older version (10.0.2) with a known high-severity vulnerability.
