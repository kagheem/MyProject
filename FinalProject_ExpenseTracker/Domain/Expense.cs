namespace FinalProject_ExpenseTracker.Domain;

public class Expense
{
    public int Id { get; }
    public int OwnerId { get; }
    public DateTime Date { get; }

    // The category is optional, so an expense can exist without one.
    public int? CategoryId { get; private set; }

    // These can be changed, but only through the Update method below.
    public string Description { get; private set; }
    public decimal Amount { get; private set; }

    public Expense(int id, int ownerId, string description, decimal amount, DateTime date, int? categoryId = null)
    {
        if (ownerId <= 0)
        {
            throw new ArgumentException("An expense must belong to a user.");
        }

        CheckDescription(description);
        CheckAmount(amount);

        Id = id;
        OwnerId = ownerId;
        Description = description;
        Amount = amount;
        Date = date;
        CategoryId = categoryId;
    }

    // The only way to change an existing expense.
    // It uses the same rules as the constructor.
    public void Update(string description, decimal amount, int? categoryId = null)
    {
        CheckDescription(description);
        CheckAmount(amount);

        Description = description;
        Amount = amount;
        CategoryId = categoryId;
    }

    private static void CheckDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be empty.");
        }
    }

    private static void CheckAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }
    }

    public override string ToString()
    {
        return $"#{Id} {Date:yyyy-MM-dd} {Description} - {Amount}";
    }
}