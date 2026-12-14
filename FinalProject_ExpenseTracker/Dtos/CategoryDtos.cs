using System.ComponentModel.DataAnnotations;
using FinalProject_ExpenseTracker.Domain;

namespace FinalProject_ExpenseTracker.Dtos;

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Name must be 1 to 50 characters.")]
    public string Name { get; set; } = "";
}

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public static CategoryDto FromCategory(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name
        };
    }
}
