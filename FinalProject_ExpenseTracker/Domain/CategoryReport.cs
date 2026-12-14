namespace FinalProject_ExpenseTracker.Domain;

public class CategoryReport
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public decimal GrandTotal { get; set; }
    public int ExpenseCount { get; set; }
    public List<CategoryTotal> Categories { get; set; } = new();
}
