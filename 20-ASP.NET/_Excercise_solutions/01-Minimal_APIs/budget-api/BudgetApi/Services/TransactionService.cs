using System.Collections.Concurrent;
using BudgetApi.Dtos.Transactions;
using BudgetApi.Models;

namespace BudgetApi.Services;

// Speichert Transaktionen nur im Arbeitsspeicher; beim Beenden der App gehen die Daten verloren.
public class TransactionService : ITransactionService
{
    // * ConcurrentDictionary ist thread-sicher – wichtig, weil alle gleichzeitigen Requests denselben Singleton nutzen.
    private readonly ConcurrentDictionary<Guid, Transaction> _transactions = new();

    // Das Interface gibt bereits Task zurück (Task.FromResult), damit später EF Core mit echtem await ohne Änderung an den Endpoints passt.
    public Task<IReadOnlyList<TransactionResponseDto>> GetAllAsync()
    {
        IReadOnlyList<TransactionResponseDto> transactions = _transactions
            .Values.OrderByDescending(t => t.Timestamp)
            .Select(ToDto)
            .ToList();

        return Task.FromResult(transactions);
    }

    public Task<IReadOnlyList<TransactionResponseDto>> GetInRangeAsync(DateOnly start, DateOnly end)
    {
        // ? Warum .DateTime statt .UtcDateTime beim Kalendertag?
        // .DateTime nutzt den eigenen Offset des Zeitstempels; mit .UtcDateTime würde 2026-03-01T00:30:00+01:00 auf den 28. Februar rutschen.
        IReadOnlyList<TransactionResponseDto> transactions = _transactions
            .Values.Where(t =>
            {
                var day = DateOnly.FromDateTime(t.Timestamp.DateTime);
                return day >= start && day <= end;
            })
            .OrderBy(t => t.Timestamp)
            .Select(ToDto)
            .ToList();

        return Task.FromResult(transactions);
    }

    public Task<TransactionResponseDto?> GetByIdAsync(Guid id)
    {
        if (!_transactions.TryGetValue(id, out var found))
        {
            // null hat keinen eigenen Typ, deshalb steht der Rückgabetyp explizit in spitzen Klammern.
            return Task.FromResult<TransactionResponseDto?>(null);
        }

        return Task.FromResult<TransactionResponseDto?>(ToDto(found));
    }

    public Task<TransactionResponseDto> CreateAsync(CreateTransactionDto dto)
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Timestamp = dto.Timestamp ?? DateTimeOffset.UtcNow,
            // Die Validierung hat vor dem Handler bereits geprüft, dass Type gesetzt ist (! wie in TypeScript, .Value holt den Enum aus TransactionType?).
            Type = dto.Type!.Value,
            Description = dto.Description,
            Amount = dto.Amount,
        };

        // transaction.Type = dto.Type; // Fehler CS0266: TransactionType? lässt sich ohne .Value nicht direkt einem TransactionType zuweisen
        _transactions[transaction.Id] = transaction;
        return Task.FromResult(ToDto(transaction));
    }

    public Task<TransactionResponseDto?> UpdateAsync(Guid id, UpdateTransactionDto dto)
    {
        if (!_transactions.TryGetValue(id, out var transaction))
        {
            return Task.FromResult<TransactionResponseDto?>(null);
        }

        transaction.Type = dto.Type!.Value;
        transaction.Description = dto.Description;
        transaction.Amount = dto.Amount;
        transaction.Timestamp = dto.Timestamp!.Value;

        return Task.FromResult<TransactionResponseDto?>(ToDto(transaction));
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        return Task.FromResult(_transactions.TryRemove(id, out _));
    }

    private static TransactionResponseDto ToDto(Transaction transaction)
    {
        return new TransactionResponseDto(
            transaction.Id,
            transaction.Timestamp,
            transaction.Type,
            transaction.Description,
            transaction.Amount
        );
    }
}
