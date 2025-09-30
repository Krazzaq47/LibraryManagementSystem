using LibraryManagementSystem.DTOs.Requests;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBooks _books;

        public BooksController(IBooks books)
        {
            _books = books;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var getAllBookss = await _books.GetAllAsync();
            return Ok(getAllBookss);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var books = await _books.GetByIdAsync(id);
            if (books == null) return NotFound();
            return Ok(books);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBooksRequest request)
        {
            var book = await _books.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = book.BookId}, book);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateBooksRequest request)
        {
            if (id != request.BookId) return BadRequest();
            var books = await _books.UpdateAsync(request);
            if (books == null) return NotFound();
            return Ok(books);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _books.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
