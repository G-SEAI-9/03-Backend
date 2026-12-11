using System.ComponentModel.DataAnnotations;
using BudgetApi.Models;

namespace BudgetApi.Dtos.Transactions;

// * [property: ...] hängt die Attribute direkt an die Property, damit OpenAPI minLength/maxLength/minimum/maximum übernimmt.
// ? Warum ist Type als TransactionType? nullable?
// Ohne ? würde ein fehlendes Feld still den Enum-Standardwert 0 (Income) annehmen, statt an [Required] zu scheitern.
public record CreateTransactionDto(
    [property: Required] TransactionType? Type,
    [property: Required, StringLength(200, MinimumLength = 1)] string Description,
    // Amount braucht kein ?: Fehlt das Feld im JSON, wird decimal 0 und scheitert an [Range(0.01, ...)].
    [property: Range(0.01, 1_000_000)] decimal Amount,
    // Timestamp bleibt optional (= null für OpenAPI): Fehlt er im JSON, setzt TransactionService die aktuelle UTC-Zeit.
    DateTimeOffset? Timestamp = null
);
