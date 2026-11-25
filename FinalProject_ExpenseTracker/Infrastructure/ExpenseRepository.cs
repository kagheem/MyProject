using FinalProject_ExpenseTracker.Domain;

namespace FinalProject_ExpenseTracker.Infrastructure;

public class ExpenseRepository
{
    private readonly AppDbContext _db;

    public ExpenseRepository(AppDbContext db)
    {
        _db = db;
    }

    // Only the expenses that belong to one user.
    public List<Expense> GetByOwner(int ownerId)
    {
        return _db.Expenses.Where(e => e.OwnerId == ownerId).ToList();
    }

    public Expense? GetById(int id)
    {
        return _db.Expenses.FirstOrDefault(e => e.Id == id);
    }

    // The database chooses the Id itself, so we return 0.
    public int GetNextId()
    {
        return 0;
    }

    public void Add(Expense expense)
    {
        _db.Expenses.Add(expense);
        _db.SaveChanges();
    }

    // Saves the changes made to an expense that was loaded from the database.
    public void Update(Expense expense)
    {
        _db.Expenses.Update(expense);
        _db.SaveChanges();
    }

    public void Remove(Expense expense)
    {
        _db.Expenses.Remove(expense);
        _db.SaveChanges();
    }
}