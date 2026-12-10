var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/openapi/v1.json",
        "Library API V1"
    );
});

var books = new List<Book>
{
    new(1, "Dune", "Frank Herbert"),
    new(2, "Clean Code", "Robert C. Martin"),
    new(3, "1984", "George Orwell")
};

// Endpoint de santé (Health check)
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", service = "LibraryApi", timestamp = DateTime.UtcNow }));

// Endpoints API
app.MapGet("/api/books/all", () => Results.Ok(books));

app.MapGet("/api/books/{id:int}", (int id) =>
{
    var book = books.FirstOrDefault(b => b.Id == id);
    return book is not null ? Results.Ok(book) : Results.NotFound(new { message = $"Book {id} Not Found" });
});

app.MapPost("/api/books/create", (Book book) =>
{
    var nextId = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;
    var newBook = book with { Id = nextId };

    books.Add(newBook);

    return Results.Created($"/api/books/{newBook.Id}", newBook);
});

app.Run();

public record Book(int Id, string Title, string Author);
public partial class Program { }