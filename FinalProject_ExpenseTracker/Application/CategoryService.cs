using FinalProject_ExpenseTracker.Domain;
using FinalProject_ExpenseTracker.Infrastructure;

namespace FinalProject_ExpenseTracker.Application;

public class CategoryService
{
    private readonly CategoryRepository _categories;

    public CategoryService(CategoryRepository categories)
    {
        _categories = categories;
    }

    public List<Category> GetCategories(int userId)
    {
        return _categories.GetByOwner(userId);
    }

    public Category? GetCategory(int userId, int id)
    {
        Category? category = _categories.GetById(id);

        if (category == null || category.OwnerId != userId)
        {
            return null;
        }

        return category;
    }

    public Category AddCategory(int userId, string name)
    {
        string cleanName = name.Trim();

        if (_categories.NameExists(userId, cleanName))
        {
            throw new ArgumentException("You already have a category with that name.");
        }

        Category category = new Category(0, userId, cleanName);
        _categories.Add(category);
        return category;
    }

    public bool DeleteCategory(int userId, int id)
    {
        Category? category = GetCategory(userId, id);

        if (category == null)
        {
            return false;
        }

        if (_categories.IsUsed(category.Id))
        {
            throw new ArgumentException("This category still has expenses. Move or delete them first.");
        }

        _categories.Remove(category);
        return true;
    }
}
