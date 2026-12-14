-- Queries to show at the defense.
-- Run them in Visual Studio: SQL Server Object Explorer -> (localdb)\MSSQLLocalDB
-- -> Databases -> ExpenseTrackerFinalDb -> right-click -> New Query.

USE ExpenseTrackerFinalDb;
GO

-- 1. The three tables and their data.
--    Note: no password is stored, only a hash and a salt.
SELECT Id, Username, LEFT(PasswordHash, 15) + '...' AS PasswordHash, Role FROM Users;
SELECT * FROM Categories;
SELECT * FROM Expenses;

-- 2. FILTERING (WHERE): karim's food expenses in December 2026.
SELECT e.Date, e.Description, e.Amount
FROM Expenses e
JOIN Users u      ON u.Id = e.OwnerId
JOIN Categories c ON c.Id = e.CategoryId
WHERE u.Username = 'karim'
  AND c.Name = 'Food'
  AND e.Date BETWEEN '2026-12-01' AND '2026-12-31'
ORDER BY e.Date;

-- 3. JOINING: every expense with its owner's name and its category name.
--    LEFT JOIN keeps expenses that have no category.
SELECT u.Username, e.Date, e.Description, e.Amount, ISNULL(c.Name, 'No category') AS Category
FROM Expenses e
JOIN Users u           ON u.Id = e.OwnerId
LEFT JOIN Categories c ON c.Id = e.CategoryId
ORDER BY u.Username, e.Date;

-- 4. AGGREGATION (GROUP BY + SUM + COUNT): total spent per user per category.
--    This is the same idea as GET api/reports/by-category, but for all users.
SELECT u.Username,
       ISNULL(c.Name, 'No category') AS Category,
       COUNT(*)      AS NumberOfExpenses,
       SUM(e.Amount) AS TotalSpent
FROM Expenses e
JOIN Users u           ON u.Id = e.OwnerId
LEFT JOIN Categories c ON c.Id = e.CategoryId
GROUP BY u.Username, c.Name
ORDER BY u.Username, TotalSpent DESC;

-- 5. AGGREGATION per user: number of expenses, total and average.
SELECT u.Username,
       COUNT(e.Id)             AS NumberOfExpenses,
       ISNULL(SUM(e.Amount), 0) AS TotalSpent,
       ISNULL(AVG(e.Amount), 0) AS AverageExpense
FROM Users u
LEFT JOIN Expenses e ON e.OwnerId = u.Id
GROUP BY u.Username
ORDER BY TotalSpent DESC;

-- 6. HAVING: categories where a user spent more than 50 in total.
SELECT u.Username, c.Name AS Category, SUM(e.Amount) AS TotalSpent
FROM Expenses e
JOIN Users u      ON u.Id = e.OwnerId
JOIN Categories c ON c.Id = e.CategoryId
GROUP BY u.Username, c.Name
HAVING SUM(e.Amount) > 50
ORDER BY TotalSpent DESC;

-- 7. The keys: primary keys and foreign keys of the three tables.
SELECT fk.name AS ForeignKey,
       OBJECT_NAME(fk.parent_object_id)     AS FromTable,
       OBJECT_NAME(fk.referenced_object_id) AS ToTable,
       fk.delete_referential_action_desc    AS OnDelete
FROM sys.foreign_keys fk;
