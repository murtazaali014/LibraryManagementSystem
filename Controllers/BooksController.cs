using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _context;
        public BooksController(LibraryContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks() => await _context.Books.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            return book is null ? NotFound() : Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> AddBook(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book updatedBook)
        {
            if (id != updatedBook.Id) return BadRequest();
            _context.Entry(updatedBook).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book is null) return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id}/borrow/{memberId}")]
        public async Task<IActionResult> BorrowBook(int id, int memberId)
        {
            var book = await _context.Books.FindAsync(id);
            var member = await _context.Members.FindAsync(memberId);
            if (book is null || member is null) return NotFound();
            if (!book.IsAvailable) return BadRequest("Book is already borrowed.");
            book.IsAvailable = false;
            book.BorrowedByMemberId = memberId;
            await _context.SaveChangesAsync();
            return Ok($"Book '{book.Title}' borrowed by {member.Name}");
        }

        [HttpPost("{id}/return")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book is null) return NotFound();
            book.IsAvailable = true;
            book.BorrowedByMemberId = null;
            await _context.SaveChangesAsync();
            return Ok($"Book '{book.Title}' returned successfully.");
        }
    }
}
