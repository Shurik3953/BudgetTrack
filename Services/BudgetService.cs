using BudgetTrack.Models;

namespace BudgetTrack.Services;

public class BudgetService
{
    public List<BudgetTransaction> FilterTransactions(
        List<BudgetTransaction> transactions,
        string operationType,
        string searchText)
    {
        IEnumerable<BudgetTransaction> query = transactions;

        if (operationType != "Усі")
        {
            query = query.Where(t => t.OperationType == operationType);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            query = query.Where(t =>
                t.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                t.Category.Contains(searchText, StringComparison.OrdinalIgnoreCase));
        }

        return query.ToList();
    }

    public decimal CalculateIncome(List<BudgetTransaction> transactions)
    {
        return transactions
            .Where(t => t.OperationType == "Дохід")
            .Sum(t => t.Amount);
    }

    public decimal CalculateExpense(List<BudgetTransaction> transactions)
    {
        return transactions
            .Where(t => t.OperationType == "Витрата")
            .Sum(t => t.Amount);
    }

    public decimal CalculateBalance(List<BudgetTransaction> transactions)
    {
        return CalculateIncome(transactions) - CalculateExpense(transactions);
    }
}