using FinalProject_ExpenseTracker.Domain;
using FinalProject_ExpenseTracker.Infrastructure;

namespace FinalProject_ExpenseTracker.Application;

public class ExpenseService
{
    private readonly ExpenseRepository _expenses;

    public ExpenseService(ExpenseRepository expenses)
    {
        _expenses = expenses;
    }

    // All expenses of one user.
    public List<Expense> GetExpenses(int userId)
    {
        return _expenses.GetByOwner(userId);
    }

    // One expense, but only if it belongs to this user.
    // Returns null when it does not exist OR belongs to someone else,
    // so the API answers 404 in both cases and reveals nothing.
    public Expense? GetExpense(int userId, int id)
    {
        Expense? expense = _expenses.GetById(id);

        if (expense == null || expense.OwnerId != userId)
        {
            return null;
        }

        return expense;
    }

    // The Expense constructor checks the description and the amount.
    public Expense AddExpense(int userId, string description, decimal amount)
    {
        Expense expense = new Expense(_expenses.GetNextId(), userId, description, amount, DateTime.Today);
        _expenses.Add(expense);
        return expense;
    }

    // Changes the description and the amount of one of the user's own expenses.
    // Returns null when it does not exist OR belongs to someone else.
    public Expense? UpdateExpense(int userId, int id, string description, decimal amount)
    {
        Expense? expense = GetExpense(userId, id);

        if (expense == null)
        {
            return null;
        }

        // Pass the current category back in, so changing the text or amount
        // does not accidentally remove the expense's category.
        expense.Update(description, amount, expense.CategoryId);
        _expenses.Update(expense);
        return expense;
    }

    // Returns false when there is nothing to delete.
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
}