using FinalProject_ExpenseTracker.Domain;

namespace FinalProject_ExpenseTracker.Infrastructure;

public class CategoryRepository
{
    private readonly AppDbContext _db;

    public CategoryRepository(AppDbContext db)
    {
        _db = db;
    }

    public List<Category> GetByOwner(int ownerId)
    {
        return _db.Categories
            .Where(c => c.OwnerId == ownerId)
            .OrderBy(c => c.Name)
            .ToList();
    }

    public Category? GetById(int id)
    {
        return _db.Categories.FirstOrDefault(c => c.Id == id);
    }

    public bool NameExists(int ownerId, string name)
    {
        return _db.Categories.Any(c => c.OwnerId == ownerId && c.Name == name);
    }

    public bool IsUsed(int categoryId)
    {
        return _db.Expenses.Any(e => e.CategoryId == categoryId);
    }

    public void Add(Category category)
    {
        _db.Categories.Add(category);
        _db.SaveChanges();
    }

    public void Remove(Category category)
    {
        _db.Categories.Remove(category);
        _db.SaveChanges();
    }
}
