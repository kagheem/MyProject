using FinalProject_ExpenseTracker.Domain;
using FinalProject_ExpenseTracker.Infrastructure;

namespace FinalProject_ExpenseTracker.Application;

public class ExpenseService
{
    private readonly ExpenseRepository _expenses;
    private readonly CategoryService _categories;

    public ExpenseService(ExpenseRepository expenses, CategoryService categories)
    {
        _expenses = expenses;
        _categories = categories;
    }

    public List<Expense> GetExpenses(int userId, int? categoryId = null, DateTime? from = null, DateTime? to = null)
    {
        CheckDateRange(from, to);
        return _expenses.GetByOwner(userId, categoryId, from, to);
    }

    public Expense? GetExpense(int userId, int id)
    {
        Expense? expense = _expenses.GetById(id);

        if (expense == null || expense.OwnerId != userId)
        {
            return null;
        }

        return expense;
    }

    public Expense AddExpense(int userId, string description, decimal amount, DateTime? date = null, int? categoryId = null)
    {
        DateTime expenseDate = (date ?? DateTime.Today).Date;

        if (expenseDate > DateTime.Today)
        {
            throw new ArgumentException("The date cannot be in the future.");
        }

        CheckCategoryBelongsToUser(userId, categoryId);

        Expense expense = new Expense(_expenses.GetNextId(), userId, description, amount, expenseDate, categoryId);
        _expenses.Add(expense);
        return expense;
    }

    public Expense? UpdateExpense(int userId, int id, string description, decimal amount, int? categoryId)
    {
        Expense? expense = GetExpense(userId, id);

        if (expense == null)
        {
            return null;
        }

        CheckCategoryBelongsToUser(userId, categoryId);

        expense.Update(description, amount, categoryId);
        _expenses.Update(expense);
        return expense;
    }

    public bool DeleteExpense(int userId, int id)
    {
        Expense? expense = GetExpense(userId, id);

        if (expense == null)
        {
            return false;
        }

        _expenses.Remove(expense);
        return true;
    }

    public CategoryReport GetCategoryReport(int userId, DateTime? from = null, DateTime? to = null)
    {
        CheckDateRange(from, to);

        List<CategoryTotal> lines = _expenses.GetTotalsByCategory(userId, from, to);

        return new CategoryReport
        {
            From = from?.Date,
            To = to?.Date,
            GrandTotal = lines.Sum(l => l.Total),
            ExpenseCount = lines.Sum(l => l.Count),
            Categories = lines
        };
    }

    private void CheckCategoryBelongsToUser(int userId, int? categoryId)
    {
        if (categoryId != null && _categories.GetCategory(userId, categoryId.Value) == null)
        {
            throw new ArgumentException("Category not found.");
        }
    }

    private static void CheckDateRange(DateTime? from, DateTime? to)
    {
        if (from != null && to != null && from > to)
        {
            throw new ArgumentException("'from' must be before 'to'.");
        }
    }
}
