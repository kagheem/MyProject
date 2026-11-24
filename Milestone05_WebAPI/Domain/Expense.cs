namespace Milestone05_WebAPI.Domain;

public class Expense
{
    public int Id { get; }
    public int OwnerId { get; }
    public DateTime Date { get; }

    // These two can be changed, but only through the Update method below.
    public string Description { get; private set; }
    public decimal Amount { get; private set; }

    public Expense(int id, int ownerId, string description, decimal amount, DateTime date)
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
    }

    // The only way to change an existing expense.
    // It uses the same rules as the constructor.
    public void Update(string description, decimal amount)
    {
        CheckDescription(description);
        CheckAmount(amount);

        Description = description;
        Amount = amount;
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