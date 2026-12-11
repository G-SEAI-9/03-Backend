using System.ComponentModel.DataAnnotations;
using BudgetApi.Models;

namespace BudgetApi.Dtos.Transactions;

// ! Timestamp muss hier nullable (DateTimeOffset?) mit [Required] sein: Ohne ? würde ein fehlendes Feld still zu 0001-01-01 werden, statt 400 zu liefern.
// PUT ersetzt die komplette Transaktion, daher sind alle vier Felder Pflicht.
public record UpdateTransactionDto(
    [property: Required] TransactionType? Type,
    [property: Required, StringLength(200, MinimumLength = 1)] string Description,
    // Amount braucht kein ?: Fehlt das Feld im JSON, wird decimal 0 und scheitert an [Range(0.01, ...)].
    [property: Range(0.01, 1_000_000)] decimal Amount,
    [property: Required] DateTimeOffset? Timestamp
);
