namespace Milestone02_OOP;

public class Expense
{
    // These properties can be read from outside the class, but not changed.
    // They are set once, in the constructor.
    public int Id { get; }
    public string Description { get; }
    public decimal Amount { get; }
    public DateTime Date { get; }

    // The constructor runs when you write "new Expense(...)".
    public Expense(int id, string description, decimal amount, DateTime date)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be empty.");
        }

        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        Id = id;
        Description = description;
        Amount = amount;
        Date = date;
    }
    
    public override string ToString()
    {
        return $"#{Id} {Date:yyyy-MM-dd} {Description} - {Amount}";
    }
}