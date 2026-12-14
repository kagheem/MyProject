using FinalProject_ExpenseTracker.Domain;

namespace FinalProject_ExpenseTracker.Infrastructure;

public class ExpenseRepository
{
    private readonly AppDbContext _db;

    public ExpenseRepository(AppDbContext db)
    {
        _db = db;
    }

    public List<Expense> GetByOwner(int ownerId, int? categoryId = null, DateTime? from = null, DateTime? to = null)
    {
        IQueryable<Expense> query = _db.Expenses.Where(e => e.OwnerId == ownerId);

        if (categoryId != null)
        {
            query = query.Where(e => e.CategoryId == categoryId);
        }

        if (from != null)
        {
            query = query.Where(e => e.Date >= from.Value.Date);
        }

        if (to != null)
        {
            query = query.Where(e => e.Date <= to.Value.Date);
        }

        return query
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .ToList();
    }

    public Expense? GetById(int id)
    {
        return _db.Expenses.FirstOrDefault(e => e.Id == id);
    }

    public List<CategoryTotal> GetTotalsByCategory(int ownerId, DateTime? from = null, DateTime? to = null)
    {
        IQueryable<Expense> expenses = _db.Expenses.Where(e => e.OwnerId == ownerId);

        if (from != null)
        {
            expenses = expenses.Where(e => e.Date >= from.Value.Date);
        }

        if (to != null)
        {
            expenses = expenses.Where(e => e.Date <= to.Value.Date);
        }

        var rows =
            from e in expenses
            join c in _db.Categories on e.CategoryId equals c.Id into matches
            from c in matches.DefaultIfEmpty()
            group e by c.Name into g
            select new CategoryTotal
            {
                Category = g.Key ?? "No category",
                Count = g.Count(),
                Total = g.Sum(e => e.Amount)
            };

        return rows
            .OrderByDescending(r => r.Total)
            .ToList();
    }

    public int GetNextId()
    {
        return 0;
    }

    public void Add(Expense expense)
    {
        _db.Expenses.Add(expense);
        _db.SaveChanges();
    }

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
