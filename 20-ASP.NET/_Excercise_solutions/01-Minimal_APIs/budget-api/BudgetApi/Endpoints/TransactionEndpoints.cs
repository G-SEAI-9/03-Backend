using BudgetApi.Dtos.Transactions;
using BudgetApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BudgetApi.Endpoints;

// * TypedResults und Results<...> halten Rückgabetyp und OpenAPI-Dokumentation automatisch synchron.
public static class TransactionEndpoints
{
    public static RouteGroupBuilder MapTransactionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/transactions").WithTags("Transactions");

        group
            .MapGet("/", GetAllTransactions)
            .WithName("GetAllTransactions")
            .WithSummary("List all transactions, newest first");

        group
            .MapGet("/{id:guid}", GetTransactionById)
            .WithName("GetTransactionById")
            .WithSummary("Get one transaction by id");

        // ! AddValidation() prüft den Body schon vor dem Handler, daher kennt der Rückgabetyp das 400 nicht von allein.
        group
            .MapPost("/", CreateTransaction)
            .WithName("CreateTransaction")
            .WithSummary("Add an income or expense")
            .ProducesValidationProblem();

        group
            .MapPut("/{id:guid}", UpdateTransaction)
            .WithName("UpdateTransaction")
            .WithSummary("Replace a transaction")
            .ProducesValidationProblem();

        group
            .MapDelete("/{id:guid}", DeleteTransaction)
            .WithName("DeleteTransaction")
            .WithSummary("Delete a transaction");

        return group;
    }

    private static async Task<Ok<IReadOnlyList<TransactionResponseDto>>> GetAllTransactions(
        ITransactionService transactionService
    )
    {
        var transactions = await transactionService.GetAllAsync();
        return TypedResults.Ok(transactions);
    }

    private static async Task<Results<Ok<TransactionResponseDto>, NotFound>> GetTransactionById(
        Guid id,
        ITransactionService transactionService
    )
    {
        var transaction = await transactionService.GetByIdAsync(id);
        if (transaction is null)
        {
            return TypedResults.NotFound();
        }

        // Results<Ok<TransactionResponseDto>, NotFound> wrongResult = TypedResults.NoContent(); // Fehler CS0029: NoContent steht nicht im Rückgabetyp
        return TypedResults.Ok(transaction);
    }

    private static async Task<Created<TransactionResponseDto>> CreateTransaction(
        CreateTransactionDto dto,
        ITransactionService transactionService
    )
    {
        var transaction = await transactionService.CreateAsync(dto);
        return TypedResults.Created($"/api/transactions/{transaction.Id}", transaction);
    }

    private static async Task<Results<Ok<TransactionResponseDto>, NotFound>> UpdateTransaction(
        Guid id,
        UpdateTransactionDto dto,
        ITransactionService transactionService
    )
    {
        var transaction = await transactionService.UpdateAsync(id, dto);
        if (transaction is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(transaction);
    }

    private static async Task<Results<NoContent, NotFound>> DeleteTransaction(
        Guid id,
        ITransactionService transactionService
    )
    {
        var deleted = await transactionService.DeleteAsync(id);
        if (!deleted)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.NoContent();
    }
}
