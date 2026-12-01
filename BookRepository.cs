using Chapter.Application.Books;
using Chapter.Domain;
using Microsoft.EntityFrameworkCore;

namespace Chapter.Infrastructure.Data;

public sealed class BookRepository(ChapterDbContext db) : IBookRepository
{
    public async Task<IReadOnlyList<Book>> ListAsync(CancellationToken cancellationToken) =>
        await db.Books.AsNoTracking()
            .OrderBy(book => book.Title)
            .ThenBy(book => book.Id)
            .ToListAsync(cancellationToken);

    public Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        db.Books.SingleOrDefaultAsync(book => book.Id == id, cancellationToken);

    public Task<bool> IsbnExistsAsync(string isbn, int? exceptId, CancellationToken cancellationToken) =>
        db.Books.AnyAsync(
            book => book.Isbn == isbn && (!exceptId.HasValue || book.Id != exceptId.Value),
            cancellationToken);

    public async Task AddAsync(Book book, CancellationToken cancellationToken)
    {
        db.Books.Add(book);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception) when (SqlServerConstraint.IsUniqueViolation(exception))
        {
            throw new DuplicateIsbnException();
        }
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception) when (SqlServerConstraint.IsUniqueViolation(exception))
        {
            throw new DuplicateIsbnException();
        }
    }

    public void Delete(Book book) => db.Books.Remove(book);
}
