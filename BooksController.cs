using Chapter.Application.Books;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.Api.Controllers;

[ApiController]
[Route("api/books")]
public sealed class BooksController(IBookService books) : ControllerBase
{
    /// <summary>Returns all books ordered by title.</summary>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<BookResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BookResponse>>> List(CancellationToken cancellationToken) =>
        Ok(await books.ListAsync(cancellationToken));

    /// <summary>Returns a book by its identifier.</summary>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType<BookResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookResponse>> Get(int id, CancellationToken cancellationToken)
    {
        var book = await books.GetAsync(id, cancellationToken);
        return book is null ? NotFound(new ProblemDetails
        {
            Title = "Book not found",
            Status = StatusCodes.Status404NotFound,
            Detail = $"No book with id {id} exists."
        }) : Ok(book);
    }

    /// <summary>Creates a book. Requires an authenticated user.</summary>
    [Authorize]
    [HttpPost]
    [ProducesResponseType<BookResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookResponse>> Create(CreateBookRequest request, CancellationToken cancellationToken)
    {
        var book = await books.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
    }

    /// <summary>Replaces all editable book fields. Requires an authenticated user.</summary>
    [Authorize]
    [HttpPut("{id:int}")]
    [ProducesResponseType<BookResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookResponse>> Update(int id, UpdateBookRequest request, CancellationToken cancellationToken)
    {
        var book = await books.UpdateAsync(id, request, cancellationToken);
        return book is null ? NotFound(new ProblemDetails
        {
            Title = "Book not found",
            Status = StatusCodes.Status404NotFound,
            Detail = $"No book with id {id} exists."
        }) : Ok(book);
    }

    /// <summary>Updates selected book fields. Requires an authenticated user.</summary>
    [Authorize]
    [HttpPatch("{id:int}")]
    [ProducesResponseType<BookResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookResponse>> Patch(int id, PatchBookRequest request, CancellationToken cancellationToken)
    {
        var book = await books.PatchAsync(id, request, cancellationToken);
        return book is null ? NotFound(new ProblemDetails
        {
            Title = "Book not found",
            Status = StatusCodes.Status404NotFound,
            Detail = $"No book with id {id} exists."
        }) : Ok(book);
    }

    /// <summary>Deletes a book. Requires an authenticated administrator.</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await books.DeleteAsync(id, cancellationToken))
            return NotFound(new ProblemDetails
            {
                Title = "Book not found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"No book with id {id} exists."
            });

        return NoContent();
    }
}
