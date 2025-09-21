using Library.Infrastructure.Models;
using Library.Infrastructure.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly MyDbContext _context;

        public CategoriesController(MyDbContext context)
        {
            _context = context;
        }

        // GET: api/Categories
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _context.Categories
                .Include(c => c.Books)
                .Select(c => new CategoryDto
                {
                    Name = c.Name,
                    BookIds = c.Books.Select(b => b.Id).ToList()
                })
                .ToList();

            return Ok(categories);
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _context.Categories
                .Include(c => c.Books)
                .FirstOrDefault(c => c.Id == id);

            if (category == null) return NotFound();

            var dto = new CategoryDto
            {
                Name = category.Name,
                BookIds = category.Books.Select(b => b.Id).ToList()
            };

            return Ok(dto);
        }

        // POST: api/Categories
        [HttpPost]
        public IActionResult Create([FromBody] CategoryDto categoryDto)
        {
            if (categoryDto == null) return BadRequest();

            var category = new Category
            {
                Name = categoryDto.Name,
                Books = new List<Book>()
            };

            if (categoryDto.BookIds != null)
            {
                foreach (var bookId in categoryDto.BookIds)
                {
                    var book = _context.Books.Find(bookId);
                    if (book != null)
                        category.Books.Add(book);
                }
            }

            _context.Categories.Add(category);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = category.Id }, categoryDto);
        }

        // PUT: api/Categories/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CategoryDto categoryDto)
        {
            var existing = _context.Categories
                .Include(c => c.Books)
                .FirstOrDefault(c => c.Id == id);

            if (existing == null) return NotFound();

            existing.Name = categoryDto.Name;
            existing.Books.Clear();

            if (categoryDto.BookIds != null)
            {
                foreach (var bookId in categoryDto.BookIds)
                {
                    var book = _context.Books.Find(bookId);
                    if (book != null)
                        existing.Books.Add(book);
                }
            }

            _context.SaveChanges();
            return Ok(categoryDto);
        }

        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();

            _context.Categories.Remove(category);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
