using System.Collections.Concurrent;
using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

public sealed class InMemoryBookStore : IBookStore
{
    private readonly ConcurrentDictionary<string, Book> _books = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Book> List(string? author = null)
    {
        IEnumerable<Book> query = _books.Values;

        if (!string.IsNullOrWhiteSpace(author))
        {
            var term = author.Trim();
            query = query.Where(b => b.Author.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query.OrderBy(b => b.Title, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public Book? GetById(string id) =>
        _books.TryGetValue(id, out var book) ? book : null;

    public void Add(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        if (!_books.TryAdd(book.Id, book))
            throw new DomainException($"Книга з Id '{book.Id}' вже існує.");
    }

    public void Update(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        _books[book.Id] = book;
    }

    public bool Remove(string id) =>
        _books.TryRemove(id, out _);
}