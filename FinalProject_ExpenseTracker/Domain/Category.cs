namespace FinalProject_ExpenseTracker.Domain;

public class Category
{
    public int Id { get; }

    // The user who owns this category. Same idea as OwnerId on Expense.
    public int OwnerId { get; }

    public string Name { get; }

    public Category(int id, int ownerId, string name)
    {
        if (ownerId <= 0)
        {
            throw new ArgumentException("A category must belong to a user.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Category name cannot be empty.");
        }

        Id = id;
        OwnerId = ownerId;
        Name = name.Trim();
    }
}