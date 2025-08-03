using Business.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace nexus_6_back.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImageController : ControllerBase
    {
        private readonly IImageService _imageService;

        public ImageController(IImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ImageDto>>> GetAll()
        {
            var images = await _imageService.GetAllAsync();
            return Ok(images);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ImageDto>> GetById(Guid id)
        {
            var image = await _imageService.GetByIdAsync(id);
            if (image == null)
                return NotFound();

            return Ok(image);
        }

        [HttpGet("type/{type}")]
        public async Task<ActionResult<List<ImageDto>>> GetByType(int type)
        {
            var images = await _imageService.GetByTypeAsync(type);
            return Ok(images);
        }

        [HttpPost]
        public async Task<ActionResult<ImageDto>> Create(CreateImageDto createImageDto)
        {
            var image = await _imageService.CreateAsync(createImageDto);
            return CreatedAtAction(nameof(GetById), new { id = image.Id }, image);
        }

        [HttpPut]
        public async Task<ActionResult<ImageDto>> Update(UpdateImageDto updateImageDto)
        {
            try
            {
                var image = await _imageService.UpdateAsync(updateImageDto);
                return Ok(image);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            try
            {
                await _imageService.DeleteAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
} 