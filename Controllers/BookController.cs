using BookAPI.Models;
using BookAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _service;

        public BookController(IBookService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            _service.AddBook(book);
            return Ok(book);
        }
        [HttpPut]
        public IActionResult UpdateBook(Book book)
        {
            _service.UpdateBook(book);
            return Ok(book);
        }

        [HttpPatch("{id}")]
        public IActionResult PartialUpdate(int id, [FromBody] Book book)
        {
            book.Id = id;
            _service.UpdateBook(book);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            _service.DeleteBook(id);
            return Ok();
        }

        [HttpGet("{id}")]
        public IActionResult GetBook(int id)
        {
            var book = _service.GetBook(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpGet]
        public IActionResult GetAllBooks() => Ok(_service.GetAllBooks());
    }
}
