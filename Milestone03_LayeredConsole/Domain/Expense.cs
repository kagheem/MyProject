namespace Milestone03_LayeredConsole.Domain;

public class Expense
{
    public int Id { get; }

    // The Id of the user who owns this expense. This is what makes data owner-specific.
    public int OwnerId { get; }

    public string Description { get; }
    public decimal Amount { get; }
    public DateTime Date { get; }

    public Expense(int id, int ownerId, string description, decimal amount, DateTime date)
    {
        if (ownerId <= 0)
        {
            throw new ArgumentException("An expense must belong to a user.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be empty.");
        }

        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        Id = id;
        OwnerId = ownerId;
        Description = description;
        Amount = amount;
        Date = date;
    }

    public override string ToString()
    {
        return $"#{Id} {Date:yyyy-MM-dd} {Description} - {Amount}";
    }
}