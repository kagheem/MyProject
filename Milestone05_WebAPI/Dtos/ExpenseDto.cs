using Milestone05_WebAPI.Domain;

namespace Milestone05_WebAPI.Dtos;

// What the API sends back. It has no OwnerId on purpose.
public class ExpenseDto
{
    public int Id { get; set; }
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }

    // Copies the values from the database class into this form.
    public static ExpenseDto FromExpense(Expense expense)
    {
        return new ExpenseDto
        {
            Id = expense.Id,
            Description = expense.Description,
            Amount = expense.Amount,
            Date = expense.Date
        };
    }
}