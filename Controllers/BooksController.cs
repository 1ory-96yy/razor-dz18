using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebApplication13.Data;
using WebApplication13.Dtos;
using WebApplication13.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication13.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BooksController(AppDbContext db) => _db = db;

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<BookDto>>> Get()
        {
            var books = await _db.Books.Select(b => new BookDto { Id = b.Id, Title = b.Title, Author = b.Author, Description = b.Description }).ToListAsync();
            return Ok(books);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BookDto>> Create([FromBody] BookDto dto)
        {
            var book = new Book { Title = dto.Title, Author = dto.Author, Description = dto.Description };
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            dto.Id = book.Id;
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, dto);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<BookDto>> GetById(int id)
        {
            var b = await _db.Books.FindAsync(id);
            if (b == null) return NotFound();
            return Ok(new BookDto { Id = b.Id, Title = b.Title, Author = b.Author, Description = b.Description });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] BookDto dto)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();
            book.Title = dto.Title;
            book.Author = dto.Author;
            book.Description = dto.Description;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}