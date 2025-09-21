using Library.Infrastructure.Models;
using Library.Infrastructure.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly MyDbContext _context;

        public BooksController(MyDbContext context)
        {
            _context = context;
        }

        // GET: api/Books
        [HttpGet]
        public IActionResult GetAll()
        {
            var books = _context.Books
                .Include(b => b.Categories) // جلب الكاتيجوريز المرتبطة
                .ToList();
            return Ok(books);
        }

        // GET: api/Books/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _context.Books
                .Include(b => b.Categories) // جلب الكاتيجوريز مع الكتاب
                .FirstOrDefault(b => b.Id == id);

            if (book == null) return NotFound();
            return Ok(book);
        }

        // POST: api/Books
        [HttpPost]
        public IActionResult Create([FromBody] BookDto bookDto)
        {
            if (bookDto == null) return BadRequest();

            var book = new Book
            {
                Title = bookDto.Title,
                Author = bookDto.Author,
                PublishedDate = bookDto.PublishedDate,
                Description = bookDto.Description,
                Categories = new List<Category>()
            };

            // ربط الكاتيجوريز بالكتاب
            if (bookDto.CategoryIds != null)
            {
                foreach (var id in bookDto.CategoryIds)
                {
                    var category = _context.Categories.Find(id);
                    if (category != null)
                        book.Categories.Add(category);
                }
            }

            _context.Books.Add(book);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        // PUT: api/Books/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] BookDto bookDto)
        {
            var existing = _context.Books
                .Include(b => b.Categories) // لازم نجيب الكاتيجوريز مع الكتاب
                .FirstOrDefault(b => b.Id == id);

            if (existing == null) return NotFound();

            // تحديث بيانات الكتاب
            existing.Title = bookDto.Title;
            existing.Author = bookDto.Author;
            existing.PublishedDate = bookDto.PublishedDate;
            existing.Description = bookDto.Description;

            // تحديث الكاتيجوريز
            existing.Categories.Clear();
            if (bookDto.CategoryIds != null)
            {
                foreach (var cid in bookDto.CategoryIds)
                {
                    var category = _context.Categories.Find(cid);
                    if (category != null)
                        existing.Categories.Add(category);
                }
            }

            _context.SaveChanges();
            return Ok(existing);
        }

        // DELETE: api/Books/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null) return NotFound();

            _context.Books.Remove(book);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
