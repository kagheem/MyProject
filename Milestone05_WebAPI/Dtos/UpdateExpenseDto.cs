using System.ComponentModel.DataAnnotations;

namespace Milestone05_WebAPI.Dtos;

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