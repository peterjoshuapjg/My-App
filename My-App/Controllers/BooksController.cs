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


        // GET api/<BooksController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return Ok();
        }

        // POST api/<BooksController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<BooksController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<BooksController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
