namespace BudgetApi.Models;

public class Transaction
{
    public Guid Id { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public TransactionType Type { get; set; }
    public string Description { get; set; } = string.Empty;

    // * Amount ist immer positiv – erst Type (Income/Expense) bestimmt das Vorzeichen im Saldo.
    public decimal Amount { get; set; }
}
