using System.Security.Cryptography;
using Api.Contracts;
using Core.Abstractions;
using Core.Domain;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Endpoints;

public static class BookEndpoints
{
    public static void MapBooks(this WebApplication app)
    {
        var group = app.MapGroup("/api/books").WithTags("Books");

        // GET /api/books та GET /api/books?author=...
        group.MapGet("/", (string? author, IBookStore store) =>
        {
            var items = store.List(author).Select(BookDto.FromDomain).ToList();
            return TypedResults.Ok(items);
        });

        // GET /api/books/{id}
        group.MapGet("/{id}", Results<Ok<BookDto>, NotFound> (string id, IBookStore store) =>
            store.GetById(id) is { } found
                ? TypedResults.Ok(BookDto.FromDomain(found))
                : TypedResults.NotFound());

        // POST /api/books
        group.MapPost("/", Results<Created<BookDto>, ValidationProblem> (SaveBookRequest request, IBookStore store) =>
        {
            if (!request.TryValidate(out var errors))
                return TypedResults.ValidationProblem(errors);

            var id = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)).ToLowerInvariant();
            var created = Book.Create(id, request.Isbn, request.Title, request.Author, request.Year, request.Copies);
            store.Add(created);

            return TypedResults.Created($"/api/books/{created.Id}", BookDto.FromDomain(created));
        });

        // PUT /api/books/{id}
        group.MapPut("/{id}", Results<Ok<BookDto>, NotFound, ValidationProblem> (string id, SaveBookRequest request, IBookStore store) =>
        {
            if (!request.TryValidate(out var errors))
                return TypedResults.ValidationProblem(errors);

            if (store.GetById(id) is null)
                return TypedResults.NotFound();

            var replacement = Book.Create(id, request.Isbn, request.Title, request.Author, request.Year, request.Copies);
            store.Update(replacement);

            return TypedResults.Ok(BookDto.FromDomain(replacement));
        });

        // DELETE /api/books/{id}
        group.MapDelete("/{id}", Results<NoContent, NotFound> (string id, IBookStore store) =>
            store.Remove(id)
                ? TypedResults.NoContent()
                : TypedResults.NotFound());
    }
}