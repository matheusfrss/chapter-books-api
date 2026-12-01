using System.ComponentModel.DataAnnotations;

namespace Chapter.Application.Books;

public sealed class CreateBookRequest
{
    [Required, StringLength(200)]
    public string Title { get; init; } = string.Empty;
    [Required, StringLength(160)]
    public string Author { get; init; } = string.Empty;
    [StringLength(20)]
    public string? Isbn { get; init; }
    [StringLength(100)]
    public string? Genre { get; init; }
    [StringLength(4000)]
    public string? Description { get; init; }
    [Range(1, 9999)]
    public int? PublishedYear { get; init; }
}

public sealed class UpdateBookRequest
{
    [Required, StringLength(200)]
    public string Title { get; init; } = string.Empty;
    [Required, StringLength(160)]
    public string Author { get; init; } = string.Empty;
    [StringLength(20)]
    public string? Isbn { get; init; }
    [StringLength(100)]
    public string? Genre { get; init; }
    [StringLength(4000)]
    public string? Description { get; init; }
    [Range(1, 9999)]
    public int? PublishedYear { get; init; }
}

public sealed class PatchBookRequest
{
    [StringLength(200)]
    public string? Title { get; init; }
    [StringLength(160)]
    public string? Author { get; init; }
    [StringLength(20)]
    public string? Isbn { get; init; }
    [StringLength(100)]
    public string? Genre { get; init; }
    [StringLength(4000)]
    public string? Description { get; init; }
    [Range(1, 9999)]
    public int? PublishedYear { get; init; }

    public bool HasChanges =>
        Title is not null || Author is not null || Isbn is not null ||
        Genre is not null || Description is not null || PublishedYear is not null;
}

public sealed record BookResponse(
    int Id, string Title, string Author, string? Isbn, string? Genre, string? Description,
    int? PublishedYear, DateTimeOffset CreatedAtUtc, DateTimeOffset UpdatedAtUtc);
