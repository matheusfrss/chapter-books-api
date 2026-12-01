using System.ComponentModel.DataAnnotations;
using Chapter.Domain;

namespace Chapter.Application.Books;

public sealed class BookService(IBookRepository repository) : IBookService
{
    public async Task<IReadOnlyList<BookResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var books = await repository.ListAsync(cancellationToken);
        return books.Select(ToResponse).ToArray();
    }

    public async Task<BookResponse?> GetAsync(int id, CancellationToken cancellationToken)
    {
        var book = await repository.GetByIdAsync(id, cancellationToken);
        return book is null ? null : ToResponse(book);
    }

    public async Task<BookResponse> CreateAsync(CreateBookRequest request, CancellationToken cancellationToken)
    {
        var isbn = NormalizeIsbn(request.Isbn);
        await EnsureIsbnAvailableAsync(isbn, null, cancellationToken);
        var book = new Book(request.Title, request.Author, isbn, request.Genre, request.Description, request.PublishedYear);
        await repository.AddAsync(book, cancellationToken);
        return ToResponse(book);
    }

    public async Task<BookResponse?> UpdateAsync(int id, UpdateBookRequest request, CancellationToken cancellationToken)
    {
        var book = await repository.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return null;

        var isbn = NormalizeIsbn(request.Isbn);
        await EnsureIsbnAvailableAsync(isbn, id, cancellationToken);
        book.Update(request.Title, request.Author, isbn, request.Genre, request.Description, request.PublishedYear);
        await repository.SaveChangesAsync(cancellationToken);
        return ToResponse(book);
    }

    public async Task<BookResponse?> PatchAsync(int id, PatchBookRequest request, CancellationToken cancellationToken)
    {
        if (!request.HasChanges)
            throw new ValidationException("Provide at least one field to update.");

        var book = await repository.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return null;

        var isbn = request.Isbn is null ? book.Isbn : NormalizeIsbn(request.Isbn);
        await EnsureIsbnAvailableAsync(isbn, id, cancellationToken);
        book.Update(
            request.Title ?? book.Title,
            request.Author ?? book.Author,
            isbn,
            request.Genre ?? book.Genre,
            request.Description ?? book.Description,
            request.PublishedYear ?? book.PublishedYear);
        await repository.SaveChangesAsync(cancellationToken);
        return ToResponse(book);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var book = await repository.GetByIdAsync(id, cancellationToken);
        if (book is null)
            return false;

        repository.Delete(book);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task EnsureIsbnAvailableAsync(string? isbn, int? exceptId, CancellationToken cancellationToken)
    {
        if (isbn is not null && await repository.IsbnExistsAsync(isbn, exceptId, cancellationToken))
            throw new DuplicateIsbnException();
    }

    private static string? NormalizeIsbn(string? isbn) =>
        string.IsNullOrWhiteSpace(isbn)
            ? null
            : isbn.Trim().Replace(" ", string.Empty).Replace("-", string.Empty).ToUpperInvariant();

    private static BookResponse ToResponse(Book book) =>
        new(book.Id, book.Title, book.Author, book.Isbn, book.Genre, book.Description,
            book.PublishedYear, book.CreatedAtUtc, book.UpdatedAtUtc);
}

public sealed class DuplicateIsbnException() : Exception("A book with this ISBN already exists.");
