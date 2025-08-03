using Business.Services;
using Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExerciseController : ControllerBase
    {
        private readonly IExerciseService _exerciseService;

        public ExerciseController(IExerciseService exerciseService)
        {
            _exerciseService = exerciseService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetAll()
        {
            var exercises = await _exerciseService.GetAllAsync();
            return Ok(exercises);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExerciseDto>> GetById(Guid id)
        {
            var exercise = await _exerciseService.GetByIdAsync(id);
            if (exercise == null)
                return NotFound();

            return Ok(exercise);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetByUserId(Guid userId)
        {
            var exercises = await _exerciseService.GetByUserIdAsync(userId);
            return Ok(exercises);
        }

        [HttpGet("type/{exerciseType}")]
        public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetByExerciseType(string exerciseType)
        {
            var exercises = await _exerciseService.GetByExerciseTypeAsync(exerciseType);
            return Ok(exercises);
        }

        [HttpPost]
        public async Task<ActionResult<ExerciseDto>> Create(CreateExerciseDto createExerciseDto)
        {
            var exercise = await _exerciseService.CreateAsync(createExerciseDto);
            return CreatedAtAction(nameof(GetById), new { id = exercise.Id }, exercise);
        }

        [HttpPut]
        public async Task<ActionResult<ExerciseDto>> Update(UpdateExerciseDto updateExerciseDto)
        {
            try
            {
                var exercise = await _exerciseService.UpdateAsync(updateExerciseDto);
                return Ok(exercise);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var result = await _exerciseService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
} 