using Business.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAll()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetById(Guid id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpGet("language/{language}")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetByLanguage(string language)
        {
            var books = await _bookService.GetByLanguageAsync(language);
            return Ok(books);
        }

        [HttpPost]
        public async Task<ActionResult<BookDto>> Create(CreateBookDto createBookDto)
        {
            var book = await _bookService.CreateAsync(createBookDto);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        [HttpPut]
        public async Task<ActionResult<BookDto>> Update(UpdateBookDto updateBookDto)
        {
            try
            {
                var book = await _bookService.UpdateAsync(updateBookDto);
                return Ok(book);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var result = await _bookService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
} 