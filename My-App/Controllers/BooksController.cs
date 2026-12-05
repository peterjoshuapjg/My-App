using Microsoft.AspNetCore.Mvc;
using My_App.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace My_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BookStore _store;

        public BooksController(BookStore store) => _store = store;

        private static bool Blank(string? s) => string.IsNullOrWhiteSpace(s);

        private NotFoundObjectResult BookNotFound() => NotFound(new ErrorResponse("Book not found"));

        // 1. GET /api/books -> 200 Book[]

        [HttpGet]

        public ActionResult<IEnumerable<Book>> GetAll()

        {

            lock (_store.Sync)

                return Ok(_store.Books.ToList());

        }

        [HttpGet("search")]
        public ActionResult<IEnumerable<Book>> Search([FromQuery] string? query, [FromQuery] string? genre)
        {
            var q = query?.Trim();
            var g = genre?.Trim();

            lock (_store.Sync)
            {
                IEnumerable<Book> result = _store.Books;

                if (!string.IsNullOrEmpty(q))
                    result = result.Where(b =>
                        b.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        b.Author.Contains(q, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrEmpty(g) && !g.Equals("All", StringComparison.OrdinalIgnoreCase))
                    result = result.Where(b => b.Genre == g);

                return Ok(result.ToList());
            }
        }


        // POST api/<BooksController>
        [HttpPost]
        public IActionResult Create([FromBody] BookInput? input)
        {
            if (Blank(input?.Title)) return BadRequest(new ErrorResponse("title is required"));
            if (Blank(input?.Author)) return BadRequest(new ErrorResponse("author is required"));

            lock (_store.Sync)
            {
                var book = new Book(
                    _store.NextId(),
                    input!.Title!.Trim(),
                    input.Author!.Trim(),
                    Blank(input.Genre) ? "" : input.Genre!.Trim(),
                    IsBorrowed: false,
                    BorrowerName: null);

                _store.Books.Add(book);
                _store.Save();

                return CreatedAtAction(nameof(GetAll), new { }, book);
            }
        }
        [HttpPatch("{id:int}/borrow")]
        public IActionResult Borrow(int id, [FromBody] BorrowInput? input)
        {
            lock (_store.Sync)
            {
                var i = _store.Books.FindIndex(b => b.Id == id);
                if (i == -1) return BookNotFound();

                if (_store.Books[i].IsBorrowed)
                    return BadRequest(new ErrorResponse("Book is already borrowed"));
                if (Blank(input?.BorrowerName))
                    return BadRequest(new ErrorResponse("borrowerName is required"));

                var updated = _store.Books[i] with { IsBorrowed = true, BorrowerName = input!.BorrowerName!.Trim() };
                _store.Books[i] = updated;
                _store.Save();
                return Ok(updated);
            }
        }
        [HttpPatch("{id:int}/return")]
        public IActionResult Return(int id)
        {
            lock (_store.Sync)
            {
                var i = _store.Books.FindIndex(b => b.Id == id);
                if (i == -1) return BookNotFound();

                var updated = _store.Books[i] with { IsBorrowed = false, BorrowerName = null };
                _store.Books[i] = updated;
                _store.Save();
                return Ok(updated);
            }
        }

        // 6. PUT /api/books/{id} {title,author,genre} -> 200 | 400 | 404
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] BookInput? input)
        {
            lock (_store.Sync)
            {
                var i = _store.Books.FindIndex(b => b.Id == id);
                if (i == -1) return BookNotFound();

                if (Blank(input?.Title)) return BadRequest(new ErrorResponse("title is required"));
                if (Blank(input?.Author)) return BadRequest(new ErrorResponse("author is required"));

                // Only title/author/genre change; borrow state is preserved.
                var updated = _store.Books[i] with
                {
                    Title = input!.Title!.Trim(),
                    Author = input.Author!.Trim(),
                    Genre = Blank(input.Genre) ? "" : input.Genre!.Trim()
                };
                _store.Books[i] = updated;
                _store.Save();
                return Ok(updated);
            }
        }

        // 7. DELETE /api/books/{id} -> 204 | 400 if borrowed | 404
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            lock (_store.Sync)
            {
                var i = _store.Books.FindIndex(b => b.Id == id);
                if (i == -1) return BookNotFound();

                if (_store.Books[i].IsBorrowed)
                    return BadRequest(new ErrorResponse("Cannot delete a borrowed book"));

                _store.Books.RemoveAt(i);
                _store.Save();
                return NoContent();
            }
        }
    }
}
