namespace Chapter.Application.Books;

public interface IBookService
{
    Task<IReadOnlyList<BookResponse>> ListAsync(CancellationToken cancellationToken);
    Task<BookResponse?> GetAsync(int id, CancellationToken cancellationToken);
    Task<BookResponse> CreateAsync(CreateBookRequest request, CancellationToken cancellationToken);
    Task<BookResponse?> UpdateAsync(int id, UpdateBookRequest request, CancellationToken cancellationToken);
    Task<BookResponse?> PatchAsync(int id, PatchBookRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
