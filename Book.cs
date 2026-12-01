namespace Chapter.Domain;

public sealed class Book
{
    private Book() { }

    public Book(string title, string author, string? isbn, string? genre, string? description, int? publishedYear)
    {
        SetDetails(title, author, isbn, genre, description, publishedYear);
        CreatedAtUtc = DateTimeOffset.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Author { get; private set; } = string.Empty;
    public string? Isbn { get; private set; }
    public string? Genre { get; private set; }
    public string? Description { get; private set; }
    public int? PublishedYear { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public void Update(string title, string author, string? isbn, string? genre, string? description, int? publishedYear)
    {
        SetDetails(title, author, isbn, genre, description, publishedYear);
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private void SetDetails(string title, string author, string? isbn, string? genre, string? description, int? publishedYear)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author is required.", nameof(author));

        Title = title.Trim();
        Author = author.Trim();
        Isbn = NormalizeIsbn(isbn);
        Genre = string.IsNullOrWhiteSpace(genre) ? null : genre.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        PublishedYear = publishedYear;
    }

    private static string? NormalizeIsbn(string? isbn) =>
        string.IsNullOrWhiteSpace(isbn)
            ? null
            : isbn.Trim().Replace(" ", string.Empty).Replace("-", string.Empty).ToUpperInvariant();
}
