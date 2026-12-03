namespace Core.Domain;

public sealed class Book
{
    public string Id { get; }
    public string Isbn { get; }
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }
    public int Copies { get; }

    private Book(string id, string isbn, string title, string author, int year, int copies)
    {
        Id = id;
        Isbn = isbn;
        Title = title;
        Author = author;
        Year = year;
        Copies = copies;
    }

    public static Book Create(string id, string isbn, string title, string author, int year, int copies)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new DomainException("Ідентифікатор книги не може бути порожнім.");
        if (string.IsNullOrWhiteSpace(isbn))
            throw new DomainException("ISBN не може бути порожнім.");
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Назва книги не може бути порожньою.");
        if (string.IsNullOrWhiteSpace(author))
            throw new DomainException("Автор не може бути порожнім.");
        if (year < 1450 || year > DateTime.UtcNow.Year + 1)
            throw new DomainException("Некоректний рік видання.");
        if (copies < 0)
            throw new DomainException("Кількість примірників не може бути від'ємною.");

        return new Book(
            id.Trim(),
            isbn.Trim().ToUpperInvariant(),
            title.Trim(),
            author.Trim(),
            year,
            copies);
    }
}