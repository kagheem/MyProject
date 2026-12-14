# Sample accounts (test data only)

These accounts exist only in the local development database `ExpenseTrackerFinalDb`.
They are test accounts for the demo, not real passwords.

| Username | Password    | Role  | Has data |
|----------|-------------|-------|----------|
| karim    | secret123   | User  | 5 categories, 12+ expenses |
| anna     | secret123   | User  | 4 categories, 7+ expenses |
| jonas    | secret123   | User  | 3 categories, 7 expenses |
| admin    | Admin2026!  | Admin | none |

## How the admin was made

`POST /api/auth/register` always creates role `User` (nobody can make themselves an admin).
So the admin was registered normally and then promoted with SQL:

```sql
UPDATE Users SET Role = 'Admin' WHERE Username = 'admin';
```

After that, log in again: the role is read into the token at login time.

## Recreate the sample data

1. Start the API.
2. Register `admin` in Swagger and run the SQL above.
3. Run `SampleData\seed-sample-data.ps1` (see the top of the file for how).
