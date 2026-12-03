using Core.Domain;

namespace Core.Abstractions;

public interface IBookStore
{
    IReadOnlyList<Book> List(string? author = null);
    Book? GetById(string id);
    void Add(Book book);
    void Update(Book book);
    bool Remove(string id);
}