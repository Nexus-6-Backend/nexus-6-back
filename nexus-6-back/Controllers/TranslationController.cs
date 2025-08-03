using Business.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TranslationController : ControllerBase
    {
        private readonly ITranslationService _translationService;

        public TranslationController(ITranslationService translationService)
        {
            _translationService = translationService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TranslationDto>>> GetAll()
        {
            var translations = await _translationService.GetAllAsync();
            return Ok(translations);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TranslationDto>> GetById(Guid id)
        {
            var translation = await _translationService.GetByIdAsync(id);
            if (translation == null)
                return NotFound();

            return Ok(translation);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<TranslationDto>>> GetByUserId(Guid userId)
        {
            var translations = await _translationService.GetByUserIdAsync(userId);
            return Ok(translations);
        }

        [HttpPost]
        public async Task<ActionResult<TranslationDto>> Create(CreateTranslationDto createTranslationDto)
        {
            var translation = await _translationService.CreateAsync(createTranslationDto);
            return CreatedAtAction(nameof(GetById), new { id = translation.Id }, translation);
        }

        [HttpPut]
        public async Task<ActionResult<TranslationDto>> Update(UpdateTranslationDto updateTranslationDto)
        {
            try
            {
                var translation = await _translationService.UpdateAsync(updateTranslationDto);
                return Ok(translation);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var result = await _translationService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
} 