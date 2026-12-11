using BudgetApi.Dtos.Reports;
using BudgetApi.Models;
using BudgetApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BudgetApi.Endpoints;

public static class ReportEndpoints
{
    public static RouteGroupBuilder MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports").WithTags("Reports");

        group
            .MapGet("/summary", GetSummary)
            .WithName("GetSummary")
            .WithSummary("Totals for a date range, optionally for one type");

        return group;
    }

    // * start und end sind Pflicht-Query-Parameter, weil DateOnly ohne ? kein Fehlen erlaubt.
    // Erwartet wird ISO-Format yyyy-MM-dd (Achtung: 01.03.2026 würde invariant als 3. Januar geparst).
    // ValidationProblem im Rückgabetyp dokumentiert 400 automatisch in OpenAPI.
    private static async Task<Results<Ok<SummaryReportResponseDto>, ValidationProblem>> GetSummary(
        DateOnly start,
        DateOnly end,
        TransactionType? type,
        IReportService reportService
    )
    {
        if (start > end)
        {
            return TypedResults.ValidationProblem(
                new Dictionary<string, string[]>
                {
                    ["end"] = ["The end date must be on or after the start date."],
                }
            );
        }

        var summary = await reportService.GetSummaryAsync(start, end, type);
        return TypedResults.Ok(summary);
    }
}
