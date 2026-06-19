namespace BudgetTrack.Models;

public class BudgetTransaction
{
    public int Id { get; set; }

    public string OperationType { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime OperationDate { get; set; }

    public string Description { get; set; } = string.Empty;
}