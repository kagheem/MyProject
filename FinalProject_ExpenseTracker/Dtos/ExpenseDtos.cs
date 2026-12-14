using System.ComponentModel.DataAnnotations;
using FinalProject_ExpenseTracker.Domain;

namespace FinalProject_ExpenseTracker.Dtos;

// What a client sends when it wants to add an expense.
// There is no OwnerId here on purpose: the owner always comes from the token.
public class CreateExpenseDto
{
    [Required(ErrorMessage = "Description is required.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Description must be 1 to 200 characters.")]
    public string Description { get; set; } = "";

    [Range(0.01, 1000000, ErrorMessage = "Amount must be between 0.01 and 1,000,000.")]
    public decimal Amount { get; set; }
}

// What a client sends when it wants to change an expense.
// Only the description and the amount can be changed.
public class UpdateExpenseDto
{
    [Required(ErrorMessage = "Description is required.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Description must be 1 to 200 characters.")]
    public string Description { get; set; } = "";

    [Range(0.01, 1000000, ErrorMessage = "Amount must be between 0.01 and 1,000,000.")]
    public decimal Amount { get; set; }
}

// What the API sends back. It has no OwnerId on purpose.
public class ExpenseDto
{
    public int Id { get; set; }
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int? CategoryId { get; set; }

    // Copies the values from the database class into this form.
    public static ExpenseDto FromExpense(Expense expense)
    {
        return new ExpenseDto
        {
            Id = expense.Id,
            Description = expense.Description,
            Amount = expense.Amount,
            Date = expense.Date,
            CategoryId = expense.CategoryId
        };
    }
}
