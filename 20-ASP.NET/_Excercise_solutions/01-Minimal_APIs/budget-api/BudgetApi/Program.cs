using System.Text.Json.Serialization;
using BudgetApi.Endpoints;
using BudgetApi.Errors;
using BudgetApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Enums als Text ("Income"/"Expense") statt als Zahlen (0/1) lesen, schreiben und in OpenAPI darstellen.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// * TransactionService hält die Daten im Speicher und muss Singleton sein.
// ReportService hängt von ITransactionService ab und wird ebenfalls als Singleton registriert.
// ? Welche Lifetimes würden für ReportService (ohne eigenen State) neben einem Singleton-TransactionService funktionieren?
// Alle drei (Singleton, Scoped, Transient) – eine Captive Dependency entsteht nur umgekehrt, wenn ein Singleton einen Scoped-Service festhält.
builder.Services.AddSingleton<ITransactionService, TransactionService>();
builder.Services.AddSingleton<IReportService, ReportService>();

builder.Services.AddOpenApi();

var app = builder.Build();

// ! UseExceptionHandler() steht als erste Middleware ganz oben vor UseStatusCodePages() und den Routen, um jeden Fehler abzufangen.
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapTransactionEndpoints();
app.MapReportEndpoints();

app.Run();
