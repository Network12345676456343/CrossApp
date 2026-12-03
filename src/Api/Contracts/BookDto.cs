using Core.Domain;

namespace Api.Contracts;

public sealed record BookDto(
    string Id,
    string Isbn,
    string Title,
    string Author,
    int Year,
    int Copies)
{
    public static BookDto FromDomain(Book book) =>
        new(book.Id, book.Isbn, book.Title, book.Author, book.Year, book.Copies);
}