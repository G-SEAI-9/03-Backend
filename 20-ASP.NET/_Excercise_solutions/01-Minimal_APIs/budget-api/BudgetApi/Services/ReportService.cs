using BudgetApi.Dtos.Reports;
using BudgetApi.Models;

namespace BudgetApi.Services;

// * ReportService hält keine eigenen Daten, sondern bekommt ITransactionService per Dependency Injection.
public class ReportService : IReportService
{
    private readonly ITransactionService _transactionService;

    public ReportService(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    public async Task<SummaryReportResponseDto> GetSummaryAsync(
        DateOnly start,
        DateOnly end,
        TransactionType? type
    )
    {
        var transactions = await _transactionService.GetInRangeAsync(start, end);

        if (type is not null)
        {
            transactions = transactions.Where(t => t.Type == type).ToList();
        }

        var totalIncome = transactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        var totalExpense = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        var net = totalIncome - totalExpense;

        return new SummaryReportResponseDto(
            start,
            end,
            type,
            totalIncome,
            totalExpense,
            net,
            transactions
        );
    }
}
