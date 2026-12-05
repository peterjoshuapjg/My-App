using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using My_App.Models;
using My_App.Services;

namespace My_App.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly BookStore _db;

    public BooksController(BookStore db) => _db = db;

    private static bool Blank(string? s) => string.IsNullOrWhiteSpace(s);

    private NotFoundObjectResult BookNotFound() => NotFound(new ErrorResponse("Book not found"));

    // 1. GET /api/books -> 200 BookResponse[]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookResponse>>> GetAll()
    {
        var books = await _db.Books.AsNoTracking().OrderBy(b => b.Id).ToListAsync();
        return Ok(books.Select(BookResponse.From));
    }

    // 3. GET /api/books/search?query=&genre= -> 200 BookResponse[]
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<BookResponse>>> Search([FromQuery] string? query, [FromQuery] string? genre)
    {
        var q = query?.Trim().ToLower();
        var g = genre?.Trim();

        IQueryable<Book> books = _db.Books.AsNoTracking();

        if (!string.IsNullOrEmpty(q))
            books = books.Where(b => b.Title.ToLower().Contains(q) || b.Author.ToLower().Contains(q));

        if (!string.IsNullOrEmpty(g) && !g.Equals("All", StringComparison.OrdinalIgnoreCase))
            books = books.Where(b => b.Genre == g);

        var result = await books.OrderBy(b => b.Id).ToListAsync();
        return Ok(result.Select(BookResponse.From));
    }

    // 2. POST /api/books -> 201 BookResponse | 400 ErrorResponse
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddBookRequest? request)
    {
        if (Blank(request?.Title)) return BadRequest(new ErrorResponse("title is required"));
        if (Blank(request?.Author)) return BadRequest(new ErrorResponse("author is required"));

        var book = new Book
        {
            Title = request!.Title!.Trim(),
            Author = request.Author!.Trim(),
            Genre = Blank(request.Genre) ? "" : request.Genre!.Trim(),
            IsBorrowed = false,
            BorrowerName = null
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync(); // Id is generated here

        return CreatedAtAction(nameof(GetAll), new { }, BookResponse.From(book));
    }

    // 4. PATCH /api/books/{id}/borrow -> 200 | 400 | 404
    [HttpPatch("{id:int}/borrow")]
    public async Task<IActionResult> Borrow(int id, [FromBody] BorrowBookRequest? request)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return BookNotFound();

        if (book.IsBorrowed) return BadRequest(new ErrorResponse("Book is already borrowed"));
        if (Blank(request?.BorrowerName)) return BadRequest(new ErrorResponse("borrowerName is required"));

        book.IsBorrowed = true;
        book.BorrowerName = request!.BorrowerName!.Trim();
        await _db.SaveChangesAsync();

        return Ok(BookResponse.From(book));
    }

    // 5. PATCH /api/books/{id}/return -> 200 | 404
    [HttpPatch("{id:int}/return")]
    public async Task<IActionResult> Return(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return BookNotFound();

        book.IsBorrowed = false;
        book.BorrowerName = null;
        await _db.SaveChangesAsync();

        return Ok(BookResponse.From(book));
    }

    // 6. PUT /api/books/{id} -> 200 | 400 | 404
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] EditBookRequest? request)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return BookNotFound();

        if (Blank(request?.Title)) return BadRequest(new ErrorResponse("title is required"));
        if (Blank(request?.Author)) return BadRequest(new ErrorResponse("author is required"));

        book.Title = request!.Title!.Trim();
        book.Author = request.Author!.Trim();
        book.Genre = Blank(request.Genre) ? "" : request.Genre!.Trim();
        await _db.SaveChangesAsync();

        return Ok(BookResponse.From(book));
    }

    // 7. DELETE /api/books/{id} -> 204 | 400 | 404
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return BookNotFound();

        if (book.IsBorrowed) return BadRequest(new ErrorResponse("Cannot delete a borrowed book"));

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}