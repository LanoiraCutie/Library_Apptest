using Library_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace Library_App.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BooksController(LibraryDbContext context)
        {
            _context = context;
        }

        //GET: Books
        //GET: Books? sortBy = { fieldName }
        //Ano mas maangas 1.eto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks(string? sortBy)
        {
            var books = _context.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                books = sortBy.ToLower().Replace(" ", "") switch
                {
                    "title" => books.OrderBy(b => b.Title),
                    "author" => books.OrderBy(b => b.Author),
                    "publishedyear" => books.OrderBy(b => b.PublishedYear),
                    _ => null
                };

                if (books == null)
                    return BadRequest("Invalid field name");
            }

            return Ok(await books.ToListAsync());
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sortBy">niga</param>
        /// <param name="orderBy">niga</param>
        /// <returns></returns>
        /// 

        //o 2.eto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooksTest(string? sortBy, string? orderBy)
        {
            var books = _context.Books.AsQueryable();
            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                if (orderBy.Equals("asc", StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.IsNullOrWhiteSpace(sortBy))
                    {
                        books = sortBy.ToLower().Replace(" ", "") switch
                        {
                            "title" => books.OrderBy(b => b.Title),
                            "author" => books.OrderBy(b => b.Author),
                            "publishedyear" => books.OrderBy(b => b.PublishedYear),
                            _ => null
                        };
                    }
                }
                else if (orderBy.Equals("desc", StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.IsNullOrWhiteSpace(sortBy))
                    {
                        books = sortBy.ToLower().Replace(" ", "") switch
                        {
                            "title" => books.OrderByDescending(b => b.Title),
                            "author" => books.OrderByDescending(b => b.Author),
                            "publishedyear" => books.OrderByDescending(b => b.PublishedYear),
                            _ => null
                        };
                    } else
                    {
                        books = books.OrderByDescending(b => b.Id);
                    }
                } else
                {
                    return BadRequest("Invalid order");
                }
                if (books == null)
                    return BadRequest("Invalid field name");
            }
            return Ok(await books.ToListAsync());
        }

        // GET: Books/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        // GET: Books/search?q={query_value}
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Book>>> SearchBooks(string? q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return BadRequest("Search term is required.");

            var result = await _context.Books
                .Where(b => EF.Functions.Like(b.Title, $"%{q.ToLower()}%") ||
                            EF.Functions.Like(b.Author, $"%{q.ToLower()}%"))
                .ToListAsync();

            return Ok(result);
        }

        // PUT: Books/{id}        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, Book book)
        {
            if (id != book.Id)
                return BadRequest("Please match the target id to the input id.");

            _context.Entry(book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: Books        
        [HttpPost]
        public async Task<ActionResult<Book>> PostBook(Book book)
        {
            _context.Books.Add(book);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (BookExists(book.Id))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
        }

        // DELETE: Books/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
    }
}