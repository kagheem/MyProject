using FinalProject_ExpenseTracker.Domain;

namespace FinalProject_ExpenseTracker.Dtos;

public class CategoryReportDto
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public decimal GrandTotal { get; set; }
    public int ExpenseCount { get; set; }
    public List<CategoryTotal> Categories { get; set; } = new();
}
