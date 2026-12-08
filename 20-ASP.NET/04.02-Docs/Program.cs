using Documentation.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddProblemDetails();

var app = builder.Build();

var books = new List<BookResponseDto>
{
    new(1, "Dune", "Frank Herbert"),
    new(2, "Emma", "Jane Austen"),
};

var group = app.MapGroup("/books");

group.MapGet("/", () => TypedResults.Ok(books));

group.MapGet(
    "/{id:int}",
    Results<Ok<BookResponseDto>, NotFound> (int id) =>
        books.FirstOrDefault(b => b.Id == id) is { } book
            ? TypedResults.Ok(book)
            : TypedResults.NotFound()
);

group.MapPost(
    "/",
    (CreateBookDto dto) =>
    {
        var book = new BookResponseDto(books.Count + 1, dto.Title, dto.Author);
        books.Add(book);
        return TypedResults.Created($"/books/{book.Id}", book);
    }
);

app.Run();
