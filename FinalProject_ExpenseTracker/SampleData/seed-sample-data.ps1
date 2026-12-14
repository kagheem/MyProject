# Fills the database with realistic sample data THROUGH THE API.
# Why through the API and not with SQL INSERTs? Because passwords must be hashed
# by PasswordHasher, and only the API does that.
#
# How to run:
#   1. Start the API (Ctrl+F5 in Visual Studio).
#   2. In PowerShell:  .\seed-sample-data.ps1
#      (or, if the API runs on another port: .\seed-sample-data.ps1 -BaseUrl http://localhost:5059)
#
# Safe to run twice: existing users and categories are reused, and a user who
# already has expenses does not get them added again.

param(
    [string]$BaseUrl = "http://localhost:5059"
)

$ErrorActionPreference = "Stop"

function Register-SampleUser($username, $password) {
    $body = @{ username = $username; password = $password } | ConvertTo-Json
    try {
        Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/auth/register" -ContentType "application/json" -Body $body | Out-Null
        Write-Host "Registered $username"
    } catch {
        Write-Host "$username already exists, reusing it"
    }
}

function Get-SampleToken($username, $password) {
    $body = @{ username = $username; password = $password } | ConvertTo-Json
    $result = Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/auth/login" -ContentType "application/json" -Body $body
    return @{ Authorization = "Bearer $($result.token)" }
}

function Add-SampleCategories($headers, $names) {
    foreach ($name in $names) {
        $body = @{ name = $name } | ConvertTo-Json
        try {
            Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/categories" -Headers $headers -ContentType "application/json" -Body $body | Out-Null
        } catch {
            # 400 = the category already exists. That is fine.
        }
    }

    # Return a lookup: category name -> category Id
    $map = @{}
    foreach ($c in (Invoke-RestMethod -Uri "$BaseUrl/api/categories" -Headers $headers)) {
        $map[$c.name] = $c.id
    }
    return $map
}

function Add-SampleExpenses($headers, $categories, $expenses) {
    $existing = @(Invoke-RestMethod -Uri "$BaseUrl/api/expenses" -Headers $headers)
    if ($existing.Count -ge 5) {
        Write-Host "  already has $($existing.Count) expenses, skipping"
        return
    }

    foreach ($e in $expenses) {
        $body = @{
            description = $e[0]
            amount      = $e[1]
            date        = $e[2]
            categoryId  = $(if ($e[3]) { $categories[$e[3]] } else { $null })
        } | ConvertTo-Json
        Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/expenses" -Headers $headers -ContentType "application/json" -Body $body | Out-Null
    }
    Write-Host "  added $($expenses.Count) expenses"
}

# ---------- The sample users (passwords are listed in SAMPLE-ACCOUNTS.md) ----------

$users = @(
    @{ Name = "karim"; Password = "secret123" },
    @{ Name = "anna";  Password = "secret123" },
    @{ Name = "jonas"; Password = "secret123" }
)

foreach ($u in $users) { Register-SampleUser $u.Name $u.Password }

# ---------- karim ----------
Write-Host "karim:"
$h = Get-SampleToken "karim" "secret123"
$c = Add-SampleCategories $h @("Food", "Transport", "Rent", "Entertainment", "Utilities")
Add-SampleExpenses $h $c @(
    @("Monthly rent",           450.00, "2026-11-01", "Rent"),
    @("Groceries at Rimi",       38.75, "2026-11-04", "Food"),
    @("Monthly bus pass",        29.00, "2026-11-05", "Transport"),
    @("Electricity bill",        41.20, "2026-11-10", "Utilities"),
    @("Cinema ticket",            8.50, "2026-11-15", "Entertainment"),
    @("Groceries at Maxima",     52.30, "2026-11-22", "Food"),
    @("Monthly rent",           450.00, "2026-12-01", "Rent"),
    @("Monthly bus pass",        29.00, "2026-12-03", "Transport"),
    @("Pizza with friends",      17.90, "2026-12-06", "Food"),
    @("Internet",                19.99, "2026-12-08", "Utilities"),
    @("Concert ticket",          35.00, "2026-12-12", "Entertainment"),
    @("Printer paper",            4.20, "2026-12-13", $null)
)

# ---------- anna ----------
Write-Host "anna:"
$h = Get-SampleToken "anna" "secret123"
$c = Add-SampleCategories $h @("Food", "Transport", "Books", "Gym")
Add-SampleExpenses $h $c @(
    @("Gym membership",          30.00, "2026-11-02", "Gym"),
    @("Coffee and cake",          6.40, "2026-11-09", "Food"),
    @("Bolt ride",               11.80, "2026-11-14", "Transport"),
    @("Programming book",        42.00, "2026-11-20", "Books"),
    @("Gym membership",          30.00, "2026-12-02", "Gym"),
    @("Groceries",               47.15, "2026-12-07", "Food"),
    @("Train to Kaunas",          7.90, "2026-12-11", "Transport")
)

# ---------- jonas ----------
Write-Host "jonas:"
$h = Get-SampleToken "jonas" "secret123"
$c = Add-SampleCategories $h @("Food", "Car", "Phone")
Add-SampleExpenses $h $c @(
    @("Fuel",                    60.00, "2026-11-03", "Car"),
    @("Phone plan",              12.99, "2026-11-05", "Phone"),
    @("Lunch",                    9.50, "2026-11-18", "Food"),
    @("Car wash",                 8.00, "2026-11-25", "Car"),
    @("Fuel",                    55.40, "2026-12-04", "Car"),
    @("Phone plan",              12.99, "2026-12-05", "Phone"),
    @("Christmas market food",   14.60, "2026-12-10", "Food")
)

Write-Host ""
Write-Host "Done. The admin account is created separately: see SAMPLE-ACCOUNTS.md."
