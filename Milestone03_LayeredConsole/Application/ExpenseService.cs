using Milestone03_LayeredConsole.Domain;
using Milestone03_LayeredConsole.Infrastructure;

namespace Milestone03_LayeredConsole.Application;

public class ExpenseService
{
    private readonly ExpenseRepository _expenses;
    private readonly AuthService _auth;

    public ExpenseService(ExpenseRepository expenses, AuthService auth)
    {
        _expenses = expenses;
        _auth = auth;
    }

    // Every method starts here: who is using the app right now?
    private User GetCurrentUser()
    {
        if (_auth.CurrentUser == null)
        {
            throw new InvalidOperationException("You must be logged in.");
        }

        return _auth.CurrentUser;
    }

    public List<Expense> GetMyExpenses()
    {
        User user = GetCurrentUser();
        return _expenses.GetByOwner(user.Id);
    }

    public void AddExpense(string description, decimal amount)
    {
        User user = GetCurrentUser();

        // The Expense constructor checks the description and the amount.
        Expense expense = new Expense(_expenses.GetNextId(), user.Id, description, amount, DateTime.Today);
        _expenses.Add(expense);
    }

    public List<Expense> FindMyExpenses(string text)
    {
        List<Expense> result = new List<Expense>();

        foreach (Expense expense in GetMyExpenses())
        {
            if (expense.Description.Contains(text, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(expense);
            }
        }

        return result;
    }

    public void DeleteExpense(int id)
    {
        User user = GetCurrentUser();
        Expense? expense = _expenses.GetById(id);

        // Missing and "not yours" give the same answer on purpose.
        if (expense == null || expense.OwnerId != user.Id)
        {
            throw new ArgumentException("No expense with that Id.");
        }

        _expenses.Remove(expense);
    }
}