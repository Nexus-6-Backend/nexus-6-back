using Business.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookmarkController : ControllerBase
    {
        private readonly IBookmarkService _bookmarkService;

        public BookmarkController(IBookmarkService bookmarkService)
        {
            _bookmarkService = bookmarkService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookmarkDto>>> GetAll()
        {
            var bookmarks = await _bookmarkService.GetAllAsync();
            return Ok(bookmarks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookmarkDto>> GetById(Guid id)
        {
            var bookmark = await _bookmarkService.GetByIdAsync(id);
            if (bookmark == null)
                return NotFound();

            return Ok(bookmark);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<BookmarkDto>>> GetByUserId(Guid userId)
        {
            var bookmarks = await _bookmarkService.GetByUserIdAsync(userId);
            return Ok(bookmarks);
        }

        [HttpGet("user/{userId}/book/{bookId}")]
        public async Task<ActionResult<BookmarkDto>> GetByUserAndBook(Guid userId, Guid bookId)
        {
            var bookmark = await _bookmarkService.GetByUserAndBookAsync(userId, bookId);
            if (bookmark == null)
                return NotFound();

            return Ok(bookmark);
        }

        [HttpPost]
        public async Task<ActionResult<BookmarkDto>> Create(CreateBookmarkDto createBookmarkDto)
        {
            var bookmark = await _bookmarkService.CreateAsync(createBookmarkDto);
            return CreatedAtAction(nameof(GetById), new { id = bookmark.Id }, bookmark);
        }

        [HttpPut]
        public async Task<ActionResult<BookmarkDto>> Update(UpdateBookmarkDto updateBookmarkDto)
        {
            try
            {
                var bookmark = await _bookmarkService.UpdateAsync(updateBookmarkDto);
                return Ok(bookmark);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var result = await _bookmarkService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
} 