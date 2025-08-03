using Business.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookImageController : ControllerBase
    {
        private readonly IBookImageService _bookImageService;

        public BookImageController(IBookImageService bookImageService)
        {
            _bookImageService = bookImageService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookImageDto>>> GetAll()
        {
            var bookImages = await _bookImageService.GetAllAsync();
            return Ok(bookImages);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookImageDto>> GetById(Guid id)
        {
            var bookImage = await _bookImageService.GetByIdAsync(id);
            if (bookImage == null)
                return NotFound();

            return Ok(bookImage);
        }

        [HttpGet("book/{bookId}")]
        public async Task<ActionResult<IEnumerable<BookImageDto>>> GetByBookId(Guid bookId)
        {
            var bookImages = await _bookImageService.GetByBookIdAsync(bookId);
            return Ok(bookImages);
        }

        [HttpGet("image/{imageId}")]
        public async Task<ActionResult<IEnumerable<BookImageDto>>> GetByImageId(Guid imageId)
        {
            var bookImages = await _bookImageService.GetByImageIdAsync(imageId);
            return Ok(bookImages);
        }

        [HttpPost]
        public async Task<ActionResult<BookImageDto>> Create(CreateBookImageDto createBookImageDto)
        {
            var bookImage = await _bookImageService.CreateAsync(createBookImageDto);
            return CreatedAtAction(nameof(GetById), new { id = bookImage.Id }, bookImage);
        }

        [HttpPut]
        public async Task<ActionResult<BookImageDto>> Update(UpdateBookImageDto updateBookImageDto)
        {
            try
            {
                var bookImage = await _bookImageService.UpdateAsync(updateBookImageDto);
                return Ok(bookImage);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var result = await _bookImageService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
} 